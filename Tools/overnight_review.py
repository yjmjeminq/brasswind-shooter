"""별도 Windows 데스크톱에서 커밋된 게임의 화면 크기별 플레이 검수를 반복한다."""
import argparse
import ctypes
from ctypes import wintypes
from datetime import datetime
import hashlib
import io
import json
import os
from pathlib import Path
import subprocess
import time
import uuid
import xml.etree.ElementTree as ET
import zipfile

import win32event
import win32process
from review_frames import failures, measure
from review_test_player import close_finished_player


ROOT = Path(__file__).resolve().parents[1]
LOCAL = ROOT / ".local"
LOGS = ROOT / "Logs" / "Overnight"
SIZES = ("1024x768", "1280x600", "960x540", "900x900", "1280x720")
SCREENS = ("01-pilot-select", "02-pilot-two", "03-flight", "03-flight-seo", "04-boss", "04-boss-2",
           "04-boss-3", "05-pause", "06-game-over", "07-restart", "08-stage-2",
           "08-stage-3", "09-clear", "10-bomb", "10-bomb-seo", "11-damage-1", "11-damage-2",
           "12-charge-1", "12-charge-2")


def now():
    return datetime.now().astimezone()


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def snapshot(revision):
    # 에디터를 사용자가 여는 프로젝트와 분리하고, 해당 커밋의 추적 파일만 복사한다.
    project = LOCAL / "overnight" / revision
    stamp = project / "snapshot.txt"
    if stamp.exists() and stamp.read_text().strip() == revision:
        return project
    project.mkdir(parents=True, exist_ok=True)
    archive = git("archive", "--format=zip", revision, "Assets", "Packages", "ProjectSettings")
    with zipfile.ZipFile(io.BytesIO(archive)) as source:
        for member in source.infolist():
            target = (project / member.filename).resolve()
            target.relative_to(project)
            if not member.is_dir():
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(source.read(member))
    stamp.write_text(revision)
    return project


def write_status(**data):
    data["updated"] = now().isoformat()
    path = LOGS / "status.json"
    temp = path.with_suffix(".tmp")
    temp.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    if data["state"] == "failed":
        folder = Path(data["folder"])
        stamp = datetime.fromisoformat(data["updated"]).strftime("%Y%m%d-%H%M%S-%f")
        (folder / f'failed-{data["round"]:04}-{stamp}.json').write_bytes(temp.read_bytes())
    temp.replace(path)


def attempt_prefix(folder, index, revision, size):
    base = folder / f"{index:04}-{revision[:8]}-{size}"
    prefix = base
    attempt = 1
    while prefix.with_suffix(".log").exists() or prefix.with_suffix(".xml").exists():
        attempt += 1
        prefix = folder / f"{base.name}-attempt{attempt}"
    return prefix


def run_cycle(editor, until, index, folder):
    revision = git("rev-parse", "HEAD").decode().strip()
    project = snapshot(revision)
    # 검수 창 크기가 사용자가 실행하는 일반 게임의 창 크기 설정에 기록되지 않게 한다.
    settings = project / "ProjectSettings" / "ProjectSettings.asset"
    original = settings.read_bytes()
    separate = original.replace(b"  productName: Brasswind Yard Patrol\n", b"  productName: Brasswind Standalone QA\n")
    if b"  productName: Brasswind Standalone QA\n" not in separate:
        raise RuntimeError("Cannot isolate the test player's display settings")
    if original != separate:
        settings.write_bytes(separate)
    size = SIZES[index % len(SIZES)]
    prefix = attempt_prefix(folder, index, revision, size)
    shots = folder / "frames" / revision[:8] / size
    shots.mkdir(parents=True, exist_ok=True)
    log = prefix.with_suffix(".log")
    result = prefix.with_suffix(".xml")
    args = [str(editor), "-batchmode", "-projectPath", str(project), "-runTests",
            "-testPlatform", "StandaloneWindows64", "-logFile", str(log), "-testResults", str(result)]
    env = os.environ.copy()
    for key, leaf in (("TMP", "temp"), ("TEMP", "temp"), ("APPDATA", "appdata"),
                      ("LOCALAPPDATA", "localappdata"), ("UPM_CACHE_ROOT", "upm")):
        env[key] = str(LOCAL / leaf)
    env.update(DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_CLI_HOME=str(LOCAL),
               BRASSWIND_QA_SHOTS=str(shots), BRASSWIND_QA_SIZE=size)
    name = "BrasswindQA" + uuid.uuid4().hex[:12]
    user = ctypes.WinDLL("user32", use_last_error=True)
    user.CreateDesktopW.argtypes = [wintypes.LPCWSTR, wintypes.LPCWSTR, ctypes.c_void_p,
                                     wintypes.DWORD, wintypes.DWORD, ctypes.c_void_p]
    user.CreateDesktopW.restype = wintypes.HANDLE
    user.CloseDesktop.argtypes = [wintypes.HANDLE]
    desktop = user.CreateDesktopW(name, None, None, 0, 0x1ff, None)
    if not desktop:
        raise ctypes.WinError(ctypes.get_last_error())
    started = now()
    try:
        startup = win32process.STARTUPINFO()
        startup.lpDesktop = "WinSta0\\" + name
        process, thread, pid, _ = win32process.CreateProcess(str(editor), subprocess.list2cmdline(args),
            None, None, False, 0x400, env, str(project), startup)
        thread.Close()
        state = dict(round=index + 1, revision=revision, size=size, editorPid=pid,
                     started=started.isoformat(), until=until.isoformat(), xml=str(result), frames=str(shots))
        write_status(state="running", **state)
        print(f"{started:%H:%M:%S}  round {index + 1}, {size}, {revision[:8]}, PID {pid}", flush=True)
        while win32event.WaitForSingleObject(process, 45_000) == win32event.WAIT_TIMEOUT:
            write_status(state="running", **state)
        code = win32process.GetExitCodeProcess(process)
        process.Close()
        state["closedTestPlayers"] = close_finished_player(project, log, pid, started, now())
        if code:
            raise RuntimeError(f"Unity exit {code}. {log}")
    finally:
        user.CloseDesktop(desktop)
    report = ET.parse(result).getroot()
    if report.get("result") != "Passed" or int(report.get("passed", "0")) < 2:
        raise RuntimeError(f"Test failure. {result}")
    width, height = (int(part) for part in size.split("x"))
    for name in SCREENS:
        path = shots / (name + ".png")
        with path.open("rb") as frame:
            header = frame.read(24)
        if path.stat().st_mtime < started.timestamp() or header[1:4] != b"PNG" or (
                int.from_bytes(header[16:20], "big"), int.from_bytes(header[20:24], "big")) != (width, height):
            raise RuntimeError(f"Missing or stale frame at the requested resolution. {path}")
    scores = measure(revision, shots)
    visual = prefix.with_suffix(".ui.json")
    visual.write_text(json.dumps(scores, indent=2), encoding="utf-8")
    missing = failures(scores)
    if missing:
        raise RuntimeError(f"Rendered UI differs in {', '.join(missing)}. {visual}")
    state.update(finished=now().isoformat(), passed=int(report.get("passed")),
                 captures=len(SCREENS), uiChecks=len(scores), uiReport=str(visual))
    with (folder / "cycles.jsonl").open("a", encoding="utf-8") as stream:
        stream.write(json.dumps(state, ensure_ascii=False) + "\n")
    write_status(state="round_passed", **state)
    return state


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--until", required=True, type=datetime.fromisoformat)
    parser.add_argument("--editor", type=Path, default=Path(r"C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe"))
    parser.add_argument("--interval-minutes", type=int, default=6)
    parser.add_argument("--resume", type=Path)
    options = parser.parse_args()
    if options.until.tzinfo is None or options.until <= now() or options.interval_minutes <= 0:
        parser.error("A future timezone-aware deadline and positive interval are required.")
    if not options.editor.is_file():
        parser.error("Unity editor missing.")
    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    kernel.CreateMutexW.argtypes = [ctypes.c_void_p, wintypes.BOOL, wintypes.LPCWSTR]
    kernel.CreateMutexW.restype = wintypes.HANDLE
    kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    identity = hashlib.sha256(str(ROOT).encode()).hexdigest()[:16]
    lock = kernel.CreateMutexW(None, False, "Local\\BrasswindReview" + identity)
    if not lock or ctypes.get_last_error() == 183:
        parser.error("Another review is running or the mutex is unavailable.")
    folder = options.resume.resolve() if options.resume else LOGS / now().strftime("%Y%m%d-%H%M%S")
    folder.relative_to(LOGS)
    folder.mkdir(parents=True, exist_ok=options.resume is not None)
    ledger = folder / "cycles.jsonl"
    index = len(ledger.read_text(encoding="utf-8").splitlines()) if ledger.exists() else 0
    latest = None
    try:
        while now() < options.until:
            start = time.monotonic()
            latest = run_cycle(options.editor, options.until, index, folder)
            index += 1
            remaining = min(options.interval_minutes * 60 - (time.monotonic() - start),
                            (options.until - now()).total_seconds())
            if remaining > 0:
                time.sleep(remaining)
        write_status(state="finished", rounds=index, until=options.until.isoformat(), folder=str(folder), last=latest)
    except Exception as error:
        failure = dict(round=index + 1, reason=str(error), folder=str(folder))
        path = LOGS / "status.json"
        if path.exists():
            running = json.loads(path.read_text(encoding="utf-8"))
            if (running.get("state") == "running" and running.get("round") == index + 1 and
                    Path(running["xml"]).parent == folder):
                failure.update({key: running[key] for key in ("size", "revision", "started", "xml")})
        write_status(state="failed", **failure)
        raise
    finally:
        kernel.CloseHandle(lock)


if __name__ == "__main__":
    main()

"""야간 검수 회차와 Unity XML을 대조해 아침에 읽을 결과표를 만든다."""
import argparse
import json
import os
from collections import defaultdict
from datetime import datetime
from pathlib import Path
import re
import xml.etree.ElementTree as ET


LOGS = Path(__file__).resolve().parents[1] / "Logs" / "Overnight"


def clock(value):
    return datetime.fromisoformat(value).strftime("%m-%d %H:%M:%S %z")


def relative(folder, target):
    return Path(target).resolve().relative_to(folder).as_posix()


def verified_rounds(folder):
    ledger = folder / "cycles.jsonl"
    if not ledger.exists():
        return []
    rows = []
    for line in ledger.read_text(encoding="utf-8").splitlines():
        row = json.loads(line)
        xml = ET.parse(folder / relative(folder, row["xml"])).getroot()
        cases = xml.findall(".//test-case")
        if (row["round"] != len(rows) + 1 or not cases or xml.get("result") != "Passed"
                or int(xml.get("passed")) != row["passed"] or len(cases) != row["passed"]
                or any(case.get("result") != "Passed" for case in cases)):
            raise ValueError(f'{row["round"]}회차 결과와 Unity XML이 일치하지 않습니다.')
        if "uiReport" in row:
            ui = json.loads((folder / relative(folder, row["uiReport"])).read_text(encoding="utf-8"))
            if len(ui) != row["uiChecks"]:
                raise ValueError(f'{row["round"]}회차의 화면 영역 검사 개수를 확인해야 합니다.')
        details = next((case.findtext("output") or "" for case in cases
                        if case.get("name") == "IdleRunLosesAllLivesAndCanRestart"), "")
        row["hud"] = re.findall(r"HUD portrait [12], damage [12], \d+x\d+: (\d+) changed pixels", details)
        rows.append(row)
    return rows


def incident_lines(folder, rows):
    incidents = sorted(folder.glob("failed-*.json"))
    if not incidents:
        return []
    lines = ["", "## 중단과 재검수", ""]
    for path in incidents:
        issue = json.loads(path.read_text(encoding="utf-8"))
        recovered = next((r for r in rows if r["round"] == issue["round"] and
                          datetime.fromisoformat(r["finished"]) > datetime.fromisoformat(issue["updated"])), None)
        outcome = f'재검수 통과 (`{recovered["revision"][:8]}`)' if recovered else "재검수 대기"
        proof = f'[중단 기록]({path.name})'
        if issue.get("xml") and Path(issue["xml"]).is_file():
            proof += f' · [실패한 테스트]({relative(folder, issue["xml"])})'
        lines.append(f'- {clock(issue["updated"])} · {issue["round"]}회차 · {outcome} · {proof}')
    return lines


def summary(folder, state, rows, interrupted):
    lines = ["# 야간 Windows 플레이 검수", "",
             f'마지막 상태 기록은 {clock(state["updated"])}입니다.']
    phase = state["state"]
    if phase == "failed":
        lines.append(f'{state["round"]}회차에서 검수가 중단됐습니다. {state["reason"]}')
    elif phase == "finished":
        if (state["rounds"] != len(rows) or not rows or
                datetime.fromisoformat(state["updated"]) < datetime.fromisoformat(state["until"])):
            raise ValueError("종료 시각과 완료 회차가 원기록과 일치하는지 확인해야 합니다.")
        lines.append(f'목표 시각 {clock(state["until"])}까지 검수를 마쳤습니다.')
    elif interrupted:
        lines.append("종료 기록을 남기기 전에 검수 프로세스가 끝났습니다.")
    elif phase == "running":
        lines.append(f'{state["round"]}회차를 시작했습니다. 결과는 해당 회차가 끝난 뒤 집계합니다.')
    elif phase == "round_passed":
        lines.append(f'{state["round"]}회차가 통과했습니다. 예정 종료 시각은 {clock(state["until"])}입니다.')
    else:
        raise ValueError(f"알 수 없는 검수 상태 {phase}")
    if not rows:
        return "\n".join(lines + incident_lines(folder, rows)) + "\n"
    first, last = rows[0], rows[-1]
    groups = defaultdict(list)
    for row in rows:
        groups[row["size"]].append(row)
    lines += ["", f'첫 출격은 {clock(first["started"])}, 마지막으로 통과한 회차는 {clock(last["finished"])}입니다.',
              "", f'**{len(rows)}회차 통과** · Windows 테스트 {sum(r["passed"] for r in rows)}건 · '
              f'게임 화면 캡처 {sum(r["captures"] for r in rows)}회 · '
              f'정적 UI 영역 대조 {sum(r.get("uiChecks", 0) for r in rows)}건',
              "", "같은 커밋과 해상도의 화면은 가장 최근 캡처로 갱신됩니다. 회차별 XML과 UI 측정 파일은 각각 보관합니다.",
              "", "| 실제 창 크기 | 통과 회차 | 최근 검증 커밋 | 최근 회차 증거 |",
              "|---|---:|---|---|"]
    for size, group in groups.items():
        latest = group[-1]
        frames = relative(folder, latest["frames"])
        links = [f'[테스트 XML]({relative(folder, latest["xml"])})', f'[선택]({frames}/01-pilot-select.png)',
                 f'[보스전]({frames}/04-boss.png)']
        if latest.get("uiReport"):
            links.append(f'[UI 대조]({relative(folder, latest["uiReport"])})')
        lines.append(f'| {size} | {len(group)} | `{latest["revision"][:8]}` | {" · ".join(links)} |')
    # 이전 회차에는 초상화 판독 검사가 없을 수 있다.
    measured = [group[-1] for group in groups.values() if len(group[-1]["hud"]) == 4]
    if measured:
        lines += ["", "## 피격 직후 HUD 초상화", "",
                  "정상→손상 1, 손상 1→손상 2에서 색이 24단계 이상 달라진 픽셀 수입니다. 각 창 크기의 최근 회차를 표시합니다.",
                  "", "| 실제 창 크기 | 해린 첫 피격 | 해린 두 번째 | 미나 첫 피격 | 미나 두 번째 |",
                  "|---|---:|---:|---:|---:|"]
        lines += [f'| {row["size"]} | {" | ".join(row["hud"])} |' for row in measured]
    lines.extend(incident_lines(folder, rows))
    lines.extend(["", "실물 키보드의 감촉과 스피커를 통한 청취는 검증 안 됨.",
                  "", "[전체 회차 기록](cycles.jsonl) · [마지막 상태 원본](../status.json)", ""])
    return "\n".join(lines)


def refresh(folder, interrupted=False):
    state = json.loads((LOGS / "status.json").read_text(encoding="utf-8"))
    origin = Path(state["folder"]) if "folder" in state else Path(state["xml"]).parent
    if origin.resolve() != folder:
        raise ValueError("요청한 검수 폴더와 상태 파일의 검수 폴더가 다릅니다.")
    try:
        report = summary(folder, state, verified_rounds(folder), interrupted)
    except (ValueError, OSError, ET.ParseError) as error:
        report = f"# 야간 검수 기록 확인 필요\n\n{error}\n\n[원본 회차 기록](cycles.jsonl)\n"
        state["state"] = "invalid"
    scratch = folder / f"REVIEW-{os.getpid()}.tmp"
    scratch.write_text(report, encoding="utf-8")
    scratch.replace(folder / "REVIEW.md")
    return "interrupted" if interrupted and state["state"] in ("running", "round_passed") else state["state"]


def follow(folder, pid):
    # 실제 검수 프로세스 핸들이 종료되면 결과표도 마지막 한 번만 기록하고 닫는다.
    import win32api
    import win32event
    process = win32api.OpenProcess(0x100000, False, pid)
    try:
        signature = None
        while True:
            stamp = (LOGS / "status.json").stat().st_mtime_ns
            if stamp != signature:
                phase = refresh(folder)
                if phase in ("finished", "failed", "invalid"):
                    return phase
                signature = stamp
            if win32event.WaitForSingleObject(process, 15000) == win32event.WAIT_OBJECT_0:
                return refresh(folder, interrupted=True)
    finally:
        process.Close()


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("folder", type=Path)
    parser.add_argument("--follow-pid", type=int)
    options = parser.parse_args()
    folder = options.folder.resolve()
    folder.relative_to(LOGS)
    result = follow(folder, options.follow_pid) if options.follow_pid else refresh(folder)
    print(folder / "REVIEW.md", flush=True)
    raise SystemExit(result in ("failed", "invalid", "interrupted"))

"""종료된 Unity 검수가 남긴 자기 테스트 플레이어만 확인하고 닫는다."""
from datetime import datetime
from pathlib import Path
import re

import pywintypes
import win32api
import win32com.client
import win32con
import win32event
import win32gui
import win32process


def close_windows(service, pid):
    def request_close(window, _):
        try:
            if win32process.GetWindowThreadProcessId(window)[1] == pid and win32gui.GetClassName(window) == "UnityWndClass":
                win32gui.PostMessage(window, win32con.WM_CLOSE, 0, 0)
        except pywintypes.error:
            pass  # 열거 중에 닫힌 창은 다시 열지 않는다.
        return True

    query = f"SELECT Handle FROM Win32_Thread WHERE ProcessHandle='{pid}'"
    for thread in service.ExecQuery(query):
        try:
            win32gui.EnumThreadWindows(int(thread.Handle), request_close, None)
        except pywintypes.error:
            pass  # 전용 데스크톱의 일부 스레드에는 접근 가능한 창이 없다.


def close_finished_player(project: Path, log: Path, editor_pid: int, started: datetime, ended: datetime):
    if not log.is_file():
        return []
    paths = re.findall(r"^locationPathName = (.+?)\s*$", log.read_text(encoding="utf-8", errors="replace"), re.MULTILINE)
    expected = set()
    for item in paths:
        path = Path(item).resolve()
        try:
            parts = path.relative_to(project.resolve() / "Temp").parts
        except ValueError:
            continue
        if (len(parts) == 3 and re.fullmatch(r"UnityTempFile-[0-9a-fA-F]{32}", parts[0])
                and parts[1:] == ("PlayerWithTests", "PlayerWithTests.exe") and path.is_file()):
            expected.add(path)
    if not expected:
        return []

    service = win32com.client.GetObject("winmgmts:root/cimv2")
    query = f"SELECT ProcessId FROM Win32_Process WHERE Name='PlayerWithTests.exe' AND ParentProcessId={int(editor_pid)}"
    access = win32con.PROCESS_QUERY_INFORMATION | win32con.PROCESS_VM_READ | win32con.SYNCHRONIZE | win32con.PROCESS_TERMINATE
    closed = []
    for child in service.ExecQuery(query):
        pid = int(child.ProcessId)
        try:
            handle = win32api.OpenProcess(access, False, pid)
        except pywintypes.error as error:
            if error.winerror in (87, 1168):
                continue
            raise
        try:
            if win32event.WaitForSingleObject(handle, 0) == win32event.WAIT_OBJECT_0:
                continue
            # 같은 핸들로 경로와 생성 시각을 재확인해 재사용된 PID를 배제한다.
            path = Path(win32process.GetModuleFileNameEx(handle, 0)).resolve()
            created = win32process.GetProcessTimes(handle)["CreationTime"]
            if path not in expected or not started <= created <= ended:
                continue
            method = "exited"
            if win32event.WaitForSingleObject(handle, 1000) == win32event.WAIT_TIMEOUT:
                close_windows(service, pid)
                method = "window-close"
                if win32event.WaitForSingleObject(handle, 4000) == win32event.WAIT_TIMEOUT:
                    win32api.TerminateProcess(handle, 0)
                    method = "terminated"
            if win32event.WaitForSingleObject(handle, 5000) != win32event.WAIT_OBJECT_0:
                raise RuntimeError(f"Test player {pid} is still running after editor {editor_pid} exited")
            closed.append({"pid": pid, "path": str(path), "created": created.isoformat(), "method": method})
        except pywintypes.error:
            # 경로 조회나 닫기 요청 직전에 자연 종료한 경우만 정상으로 처리한다.
            if win32event.WaitForSingleObject(handle, 0) != win32event.WAIT_OBJECT_0:
                raise
        finally:
            handle.Close()
    return closed

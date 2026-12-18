"""Runs a program on a desktop of its own, which is never shown, and waits for it to end.

A Godot capture run started through it draws there, without taking the focus or showing over the owner's windows:

    python tools/on-hidden-desktop.py <godot> --path godot res://game/tests/fx_shots.tscn --windowed --resolution 1920x1080 -- --out=<dir>

The desktop is a Windows desktop object named "HiddenShots" in the caller's window station, made the first time and
kept for the session. The program's output goes where this script's goes; its exit code is this script's.

Nobody plays a program on a desktop that is never shown, so it reads no controller: it is started with the SDL hints
of tools/no-controllers.json in its environment, which the SDL Godot reads controllers through takes over its own, and
SDL opens none and runs no thread for them. A controller dropping off USB froze every Godot run that read controllers
(#4754); one that reads none goes on.
"""
import ctypes
import json
import os
import subprocess
import sys
from ctypes import wintypes
from pathlib import Path

DESKTOP = "HiddenShots"
DESKTOP_ALL_ACCESS = 0x01FF
STARTF_USESTDHANDLES = 0x00000100
INFINITE = 0xFFFFFFFF
STD_HANDLES = (-10, -11, -12)


class StartupInfo(ctypes.Structure):
    _fields_ = [
        ("cb", wintypes.DWORD), ("lpReserved", wintypes.LPWSTR), ("lpDesktop", wintypes.LPWSTR),
        ("lpTitle", wintypes.LPWSTR), ("dwX", wintypes.DWORD), ("dwY", wintypes.DWORD), ("dwXSize", wintypes.DWORD),
        ("dwYSize", wintypes.DWORD), ("dwXCountChars", wintypes.DWORD), ("dwYCountChars", wintypes.DWORD),
        ("dwFillAttribute", wintypes.DWORD), ("dwFlags", wintypes.DWORD), ("wShowWindow", wintypes.WORD),
        ("cbReserved2", wintypes.WORD), ("lpReserved2", ctypes.c_void_p), ("hStdInput", wintypes.HANDLE),
        ("hStdOutput", wintypes.HANDLE), ("hStdError", wintypes.HANDLE),
    ]


class ProcessInformation(ctypes.Structure):
    _fields_ = [("hProcess", wintypes.HANDLE), ("hThread", wintypes.HANDLE), ("dwProcessId", wintypes.DWORD), ("dwThreadId", wintypes.DWORD)]


def main() -> int:
    if len(sys.argv) < 2:
        raise SystemExit("usage: on-hidden-desktop.py <program> [arguments...]")
    user32 = ctypes.WinDLL("user32", use_last_error=True)
    kernel32 = ctypes.WinDLL("kernel32", use_last_error=True)
    user32.CreateDesktopW.restype = wintypes.HANDLE
    user32.CreateDesktopW.argtypes = [wintypes.LPCWSTR, ctypes.c_void_p, ctypes.c_void_p, wintypes.DWORD, wintypes.DWORD, ctypes.c_void_p]
    kernel32.GetStdHandle.restype = wintypes.HANDLE
    kernel32.CreateProcessW.argtypes = [wintypes.LPCWSTR, wintypes.LPWSTR, ctypes.c_void_p, ctypes.c_void_p, wintypes.BOOL,
                                        wintypes.DWORD, ctypes.c_void_p, wintypes.LPCWSTR, ctypes.POINTER(StartupInfo),
                                        ctypes.POINTER(ProcessInformation)]
    kernel32.WaitForSingleObject.argtypes = [wintypes.HANDLE, wintypes.DWORD]
    kernel32.GetExitCodeProcess.argtypes = [wintypes.HANDLE, ctypes.POINTER(wintypes.DWORD)]
    kernel32.CloseHandle.argtypes = [wintypes.HANDLE]
    kernel32.SetHandleInformation.argtypes = [wintypes.HANDLE, wintypes.DWORD, wintypes.DWORD]

    if not user32.CreateDesktopW(DESKTOP, None, None, 0, DESKTOP_ALL_ACCESS, None):
        raise ctypes.WinError(ctypes.get_last_error(), f'The hidden desktop "{DESKTOP}" could not be made or opened.')

    startup = StartupInfo(cb=ctypes.sizeof(StartupInfo), lpDesktop=DESKTOP, dwFlags=STARTF_USESTDHANDLES)
    handles = [kernel32.GetStdHandle(which) for which in STD_HANDLES]
    for handle in handles:
        # The program writes where this script writes: its standard handles are handed down.
        if handle and handle != wintypes.HANDLE(-1).value and not kernel32.SetHandleInformation(handle, 1, 1):
            raise ctypes.WinError(ctypes.get_last_error(), "A standard handle could not be handed down.")
    startup.hStdInput, startup.hStdOutput, startup.hStdError = handles

    # The program is handed this script's environment, with the hints that keep it from reading controllers.
    os.environ.update(json.loads((Path(__file__).parent / "no-controllers.json").read_text(encoding="utf-8")))

    information = ProcessInformation()
    command = ctypes.create_unicode_buffer(subprocess.list2cmdline(sys.argv[1:]))
    if not kernel32.CreateProcessW(None, command, None, None, True, 0, None, None, ctypes.byref(startup), ctypes.byref(information)):
        raise ctypes.WinError(ctypes.get_last_error(), f"The program could not be started on the hidden desktop: {command.value}")
    try:
        if kernel32.WaitForSingleObject(information.hProcess, INFINITE) != 0:
            raise ctypes.WinError(ctypes.get_last_error(), "Waiting for the program on the hidden desktop failed.")
        code = wintypes.DWORD()
        if not kernel32.GetExitCodeProcess(information.hProcess, ctypes.byref(code)):
            raise ctypes.WinError(ctypes.get_last_error(), "The program's exit code could not be read.")
        return ctypes.c_int32(code.value).value
    finally:
        kernel32.CloseHandle(information.hThread)
        kernel32.CloseHandle(information.hProcess)


if __name__ == "__main__":
    sys.exit(main())

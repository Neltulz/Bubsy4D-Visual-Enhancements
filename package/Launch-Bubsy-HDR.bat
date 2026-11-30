@echo off
setlocal
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Launch-Bubsy-HDR.ps1"
if errorlevel 1 (
    echo.
    echo Could not launch Bubsy 4D. Read the error above.
    pause
    exit /b 1
)
exit /b 0

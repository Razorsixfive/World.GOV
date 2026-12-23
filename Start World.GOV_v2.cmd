@echo off
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Start-Portal.ps1" -ContentExport %*
if errorlevel 1 (
    echo Portal startup failed. See the error above.
    pause
    exit /b 1
)

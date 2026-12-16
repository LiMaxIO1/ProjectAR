@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build-APK.ps1"
if errorlevel 1 echo Build failed. See build.log or the error above.
pause

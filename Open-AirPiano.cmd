@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0AirPianoUnity\Tools\Editor\OpenUnity.ps1"
if errorlevel 1 pause

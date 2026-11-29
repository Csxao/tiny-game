@echo off
chcp 65001 >nul
title Unity Android Module Install
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0install-android-module.ps1"
echo.
pause

@echo off
chcp 65001 >nul
title Fix Android cmdline-tools
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0fix-cmdline-tools.ps1"
echo.
pause

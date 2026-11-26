@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Nong Trai Nang Mai - Local Server
where node >nul 2>nul
if errorlevel 1 (
  echo Khong tim thay Node.js de chay may chu WebGL.
  echo Hay cai Node.js tai https://nodejs.org/ hoac mo du an bang Unity.
  pause
  exit /b 1
)
if not exist "BuildWebGL\index.html" (
  echo Chua co ban build WebGL.
  echo Hay mo du an bang Unity va chon menu: Nong Trai ^> Build WebGL.
  pause
  exit /b 1
)
start "" "http://127.0.0.1:8000/"
node "Tools\serve.js" "BuildWebGL" 8000
pause

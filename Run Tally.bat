@echo off
setlocal
set "APP=%~dp0bin\Release\net8.0-windows\DigitalContactBook.exe"
if not exist "%APP%" (
  echo The app files are missing. Extract the full ZIP before running it.
  pause
  exit /b 1
)
start "" "%APP%"
endlocal

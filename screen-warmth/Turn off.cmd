@echo off
setlocal
if not exist "%~dp0ScreenWarmth.exe" (
 echo ScreenWarmth.exe is missing. Extract the complete package.
 exit /b 2
)
start "" /wait "%~dp0ScreenWarmth.exe" --off --quiet
set "rc=%errorlevel%"
if "%rc%"=="5" echo Colour restoration was not confirmed. Check your display before restarting.
if not "%rc%"=="0" (
 echo Check Task Manager for a remaining copy. Save work before signing out.
 if /i not "%~1"=="--quiet" pause
)
exit /b %rc%

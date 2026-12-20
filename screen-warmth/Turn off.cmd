@echo off
start "" /wait "%~dp0ScreenWarmth.exe" --off --quiet
set "rc=%errorlevel%"
if not "%rc%"=="0" (
 echo Could not confirm shutdown. Check Task Manager for an older or elevated copy.
 if /i not "%~1"=="--quiet" pause
)
exit /b %rc%

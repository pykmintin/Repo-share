@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "CSC=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo Windows x64 with the .NET Framework 4.x compiler is required.
 goto fail
)
if exist ScreenWarmth.exe (
 echo Already built. Use a fresh folder to rebuild.
 goto fail
)
"%CSC%" /nologo /win32icon:Sun.ico /target:winexe /platform:x64 /out:ScreenWarmth.exe ScreenWarmth.cs
if errorlevel 1 goto fail
start "" /wait "%~dp0ScreenWarmth.exe" --test
if not "%errorlevel%"=="0" goto fail
echo Tests passed. Open ScreenWarmth.exe to start.
if /i not "%~1"=="--quiet" pause
exit /b 0
:fail
echo Build or test failed. Do not use this build.
if /i not "%~1"=="--quiet" pause
exit /b 1

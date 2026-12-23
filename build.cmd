@echo off
rem Builds the Windows game into build\Frequency Missing with Unity 6000.0.59f2, the version the original was made with.
rem It always asks where Unity.exe is; Enter keeps the path it shows. That is the path used last time, which it keeps
rem in build-settings.txt (this PC's own: .gitignore leaves it out of the repository), or else Unity Hub's own folder
rem for editors. A folder holding Unity.exe, or holding Editor\Unity.exe, is taken too.
rem Unity's own report goes to build\unity.log.
setlocal
set "HERE=%~dp0"
set "PROJECT=%HERE:~0,-1%"
set "SETTINGS=%HERE%build-settings.txt"
set "TRIES=0"
set "DEFAULT=%ProgramFiles%\Unity\Hub\Editor\6000.0.59f2\Editor\Unity.exe"
if exist "%SETTINGS%" for /f "usebackq tokens=1,* delims==" %%A in ("%SETTINGS%") do if /i "%%A"=="UNITY" set "DEFAULT=%%B"
:ask
set "UNITY="
set /p "UNITY=Where is Unity 6000.0.59f2's Unity.exe? Press Enter for %DEFAULT%: "
if not defined UNITY set "UNITY=%DEFAULT%"
set "UNITY=%UNITY:"=%"
if exist "%UNITY%\Editor\Unity.exe" set "UNITY=%UNITY%\Editor\Unity.exe"
if exist "%UNITY%\Unity.exe" set "UNITY=%UNITY%\Unity.exe"
if exist "%UNITY%\" goto notfound
if not exist "%UNITY%" goto notfound
setlocal EnableDelayedExpansion
> "!SETTINGS!" echo(UNITY=!UNITY!
endlocal
if not exist "%HERE%build" mkdir "%HERE%build"
"%UNITY%" -batchmode -quit -projectPath "%PROJECT%" -buildTarget Win64 -executeMethod PortBuild.BuildWindows -logFile "%HERE%build\unity.log"
if errorlevel 1 goto failed
echo Built build\Frequency Missing\Frequency Missing.exe
exit /b 0
:notfound
echo There is no Unity.exe at "%UNITY%".
set /a TRIES+=1
if %TRIES% lss 3 goto ask
echo Unity was not found. Install Unity 6000.0.59f2 and run build.cmd again.
exit /b 1
:failed
echo The build failed: see build\unity.log
exit /b 1

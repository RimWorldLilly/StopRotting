@echo off
setlocal
cd /d "%~dp0"

set "GAME_ROOT=..\.."
for %%I in ("%GAME_ROOT%") do set "GAME_ROOT=%%~fI"
set "HARMONY_DLL=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"
for %%I in ("%HARMONY_DLL%") do set "HARMONY_DLL=%%~fI"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: Install the .NET SDK 10 or later.
    exit /b 1
)
for /f "tokens=1 delims=." %%V in ('dotnet --version') do set "SDK_MAJOR=%%V"
if not defined SDK_MAJOR (
    echo ERROR: Could not determine the .NET SDK version.
    exit /b 1
)
if %SDK_MAJOR% LSS 10 (
    echo ERROR: .NET SDK 10 or later is required.
    exit /b 1
)

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: Assembly-CSharp.dll not found: "%GAME_ROOT%\Assembly-CSharp.dll"
    exit /b 1
)
if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: UnityStubs.dll not found: "%GAME_ROOT%\UnityStubs.dll"
    exit /b 1
)
if not exist "%HARMONY_DLL%" (
    echo ERROR: Harmony 3.0 DLL not found: "%HARMONY_DLL%"
    exit /b 1
)

dotnet build "Source\StopRotting.csproj" --configuration Release --nologo
if errorlevel 1 exit /b 1

echo Build succeeded: "%~dp0Assemblies\StopRotting.dll"
exit /b 0

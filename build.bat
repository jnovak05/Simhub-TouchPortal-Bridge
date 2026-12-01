@echo off
set SIMHUB_DIR=C:\Program Files (x86)\SimHub
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

echo Compiling SimHubTouchPortalBridge.dll...
"%CSC%" /target:library /optimize /out:SimHubTouchPortalBridge.dll ^
  /reference:"%SIMHUB_DIR%\SimHub.Plugins.dll" ^
  /reference:"%SIMHUB_DIR%\GameReaderCommon.dll" ^
  /reference:"%SIMHUB_DIR%\log4net.dll" ^
  /reference:System.dll ^
  /reference:System.Core.dll ^
  TouchPortalBridgePlugin.cs

if %errorlevel% neq 0 (
    echo.
    echo Build failed! Check the error message above.
    pause
    exit /b %errorlevel%
)

echo.
echo Build succeeded! SimHubTouchPortalBridge.dll has been created.
pause

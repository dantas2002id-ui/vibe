@echo off
setlocal
for %%I in ("%~dp0..\..\.tools\cinza") do set "TOOLS=%%~fI"
set "PATH=%TOOLS%\node-v24.24.0-win-x64;%PATH%"
set "BLENDER_PATH=%TOOLS%\blender-4.5.18-windows-x64\blender.exe"
set "GAME_DEV_BLENDER_SHA256=8959b9801e03f57181df777b851119c82259820bc765e43754bffb0468b4254f"
"%TOOLS%\node-v24.24.0-win-x64\node.exe" "%TOOLS%\node_modules\@theisegoria\game-development-studio\dist\cli.js" %*
exit /b %errorlevel%


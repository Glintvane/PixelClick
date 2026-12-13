@echo off
setlocal DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto failed
if exist bin goto failed
mkdir bin || goto failed
for %%T in (Retro Lights Frost) do (
  for %%F in (..\Mini\%%T\*.cur ..\Mini\%%T\*.ani) do echo /resource:..\Mini\%%T\%%~nxF,%%T.%%~nxF>>bin\assets.rsp
  for %%R in (Arrow Hand Wait) do echo /resource:%%T%%R.png,%%T%%R>>bin\preview.rsp
)
set "COMMON=/nologo /target:winexe /codepage:65001 /optimize+ /win32manifest:app.manifest /win32icon:icon.ico /r:Microsoft.CSharp.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll @bin\assets.rsp Localization.cs Startup.cs SetupGuard.cs Payload.cs SchemeSwitch.cs"
"%CSC%" /out:bin\PixelClick.exe %COMMON% PixelClick.cs PointerSettings.cs Removal.cs || goto failed
"%CSC%" /out:bin\PixelClick-Setup.exe @bin\preview.rsp /resource:bin\PixelClick.exe,Application %COMMON% Picker.cs AddThemes.cs || goto failed
echo Built both programs in source\bin.
popd
pause
exit /b 0
:failed
echo Build stopped. Check the compiler and use a source folder without a bin directory.
popd
pause
exit /b 1

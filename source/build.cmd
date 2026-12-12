@echo off
setlocal DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto failed
if exist bin goto failed
mkdir bin || goto failed
for %%P in (PixelClick AddThemes) do (
  "%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 /win32icon:icon.ico /win32manifest:app.manifest /out:bin\%%P.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:Microsoft.CSharp.dll Localization.cs Startup.cs PointerSettings.cs %%P.cs || goto failed
)
echo Built both programs in source\bin.
popd
pause
exit /b 0
:failed
echo Build stopped. Check the compiler and use a source folder without a bin directory.
popd
pause
exit /b 1

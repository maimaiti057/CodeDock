@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Missing .NET Framework 4.x compiler.
  exit /b 1
)
if not exist dist mkdir dist
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /r:System.Web.Extensions.dll /out:dist\CodeSidebar.exe *.cs
if errorlevel 1 exit /b 1
copy /y CodeDock.code-profile dist\CodeDock.code-profile >nul || exit /b 1
echo Built dist\CodeSidebar.exe and dist\CodeDock.code-profile

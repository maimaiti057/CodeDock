@echo off
setlocal
cd /d "%~dp0"
if not exist dist mkdir dist
cd layout-extension
call npx.cmd --yes --ignore-scripts --registry=https://registry.npmjs.org @vscode/vsce@4.1.1 package --no-dependencies --allow-missing-repository --skip-license --out ../dist/CodeDock-Layout.vsix
exit /b %errorlevel%

@echo off
setlocal
cd /d "%~dp0"
set "fw=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
"%fw%\MSBuild.exe" PizzaTime\PizzaTime.csproj /nologo /v:minimal /t:Rebuild /p:Configuration=Release "/p:_TargetFrameworkDirectories=%fw%" "/p:_FullFrameworkReferenceAssemblyPaths=%fw%" "/p:WinFXAssemblyDirectory=%fw%\WPF"
if errorlevel 1 exit /b 1
echo Built PizzaTime\bin\Release\PizzaTime.exe

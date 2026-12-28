@echo off
setlocal
cd /d "%~dp0.."
set "fw=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
if not exist "Tests\bin" mkdir "Tests\bin"
"%fw%\csc.exe" /nologo /codepage:65001 /out:Tests\bin\OrderTests.exe PizzaTime\Models\*.cs Tests\OrderTests.cs
if errorlevel 1 exit /b 1
Tests\bin\OrderTests.exe

@echo off
cd /d "%~dp0"
dotnet run --project RestWebApi -c Release
pause

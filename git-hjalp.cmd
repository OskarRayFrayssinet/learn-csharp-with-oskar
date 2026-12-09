@echo off
rem Git-hjalpen: visar hur allt ar kopplat, hittar problem och rattar dem.
chcp 65001 >nul
cd /d "%~dp0"
echo Startar Git-hjalpen (forsta gangen tar det en halv minut)...
dotnet run --project verktyg\HamtaNytt -v q -- doktor "%~dp0."
echo.
pause

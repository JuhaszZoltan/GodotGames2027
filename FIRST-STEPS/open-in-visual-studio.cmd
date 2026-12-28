@echo off
rem Opens a script in the Visual Studio window that is editing its solution.
rem If there is no such window, it starts Visual Studio with the whole project.
rem
rem 1. Copy this file next to the Godot .exe.
rem 2. In Godot: Editor > Editor Settings > Text Editor > External > Exec Path

setlocal
set "tool=%~dp0GodotSharp\Tools\GodotTools.OpenVisualStudio.dll"
set "folder=%~dp1"

:search
for /f "delims=" %%s in ('dir /b "%folder%*.sln" 2^>nul') do (
    dotnet "%tool%" "%folder%%%s" "%~f1"
    exit /b
)

for %%p in ("%folder%..") do set "parent=%%~fp"
if not "%parent:~-1%"=="\" set "parent=%parent%\"
if "%parent%"=="%folder%" exit /b 1
set "folder=%parent%"
goto search

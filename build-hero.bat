@echo off
setlocal
cd /d "%~dp0"

if not exist "..\terraria-modder\src\Core\TerrariaModder.Core.csproj" (
    echo ERROR: No encuentro ..\terraria-modder.
    echo Clona Inidar1/terraria-modder al mismo directorio padre que g4.
    exit /b 1
)

if not exist "..\terraria-modder\Terraria\Terraria.exe" (
    echo ERROR: Terraria no esta enlazado en terraria-modder\Terraria.
    echo Ejecuta setup.bat dentro del repositorio terraria-modder.
    exit /b 1
)

dotnet build "TerrariaModder\HERO\HERO.csproj" -c Release --nologo
if errorlevel 1 exit /b 1

if not exist "build\HERO" mkdir "build\HERO"
copy /Y "TerrariaModder\HERO\manifest.json" "build\HERO\manifest.json" >nul
if errorlevel 1 exit /b 1

echo.
echo HERO compilado:
echo %CD%\build\HERO\HERO.dll
echo.
echo Copia HERO.dll y manifest.json a:
echo Terraria\TerrariaModder\mods\hero\

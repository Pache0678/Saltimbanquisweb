@echo off
REM Script para iniciar MongoDB con Docker

echo ========================================
echo HopGalaxy MongoDB Setup
echo ========================================
echo.

REM Verificar si Docker está instalado
docker --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: Docker no está instalado o no está en PATH
    echo Por favor instala Docker desde https://www.docker.com/products/docker-desktop
    pause
    exit /b 1
)

echo [1] Iniciando MongoDB con Docker...
docker-compose up -d

echo.
echo [2] Esperando a que MongoDB esté listo...
timeout /t 10

echo.
echo [3] Verificando conexión...
docker exec hop_galaxy_mongodb mongosh --eval "db.version()" 2>nul
if errorlevel 0 (
    echo.
    echo ✓ MongoDB está corriendo correctamente en localhost:27017
    echo ✓ Base de datos: HopGalaxy
    echo.
    echo Puedes ver los datos en MongoDB Compass:
    echo   mongodb://localhost:27017
    echo.
) else (
    echo.
    echo ✗ MongoDB está arrancando, intenta nuevamente en unos segundos
    echo.
)

echo [4] Iniciando API...
cd hop-galaxy-minimal-api
dotnet run

pause

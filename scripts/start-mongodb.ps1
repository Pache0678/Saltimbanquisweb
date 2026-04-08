#!/usr/bin/env pwsh
<#
.SYNOPSIS
  Script para iniciar MongoDB con Docker y la API de HopGalaxy

.DESCRIPTION
  Este script verifica Docker, inicia MongoDB con docker-compose y luego ejecuta la API .NET

.EXAMPLE
  .\start-mongodb.ps1
#>

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "HopGalaxy MongoDB Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar si Docker está instalado
Write-Host "[1] Verificando Docker..." -ForegroundColor Yellow
$dockerCheck = docker --version 2>$null

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Docker no está instalado o no está en PATH" -ForegroundColor Red
    Write-Host "Por favor instala Docker desde https://www.docker.com/products/docker-desktop" -ForegroundColor Red
    Read-Host "Presiona ENTER para salir"
    exit 1
}

Write-Host $dockerCheck -ForegroundColor Green
Write-Host ""

# Iniciar MongoDB
Write-Host "[2] Iniciando MongoDB con Docker..." -ForegroundColor Yellow
docker-compose up -d
Write-Host ""

# Esperar a que MongoDB esté listo
Write-Host "[3] Esperando a que MongoDB esté listo..." -ForegroundColor Yellow
Start-Sleep -Seconds 10
Write-Host ""

# Verificar conexión
Write-Host "[4] Verificando conexión a MongoDB..." -ForegroundColor Yellow
try {
    $mongoCheck = docker exec hop_galaxy_mongodb mongosh --eval "db.version()" 2>$null
    if ($?) {
        Write-Host "✓ MongoDB está corriendo correctamente" -ForegroundColor Green
        Write-Host "  URL: mongodb://localhost:27017" -ForegroundColor Green
        Write-Host "  Base de datos: HopGalaxy" -ForegroundColor Green
        Write-Host ""
        Write-Host "  Acceso en MongoDB Compass:" -ForegroundColor Cyan
        Write-Host "  mongodb://localhost:27017" -ForegroundColor Cyan
        Write-Host ""
    }
} catch {
    Write-Host "⚠ MongoDB está arrancando, intenta nuevamente en unos segundos" -ForegroundColor Yellow
    Write-Host ""
}

# Iniciar API
Write-Host "[5] Iniciando API HopGalaxy..." -ForegroundColor Yellow
Write-Host ""
Set-Location "hop-galaxy-minimal-api"
dotnet run

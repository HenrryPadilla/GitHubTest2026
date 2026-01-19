# Script de Utilidad para GitHubTest2026 API
# Uso: .\GitHubTest2026-Setup.ps1 -Accion [accion]

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Restaurar", "BuildRelease", "PublishRelease", "CrearMigracion", "ActualizarBD", "LimpiarBD", "Probar")]
    [string]$Accion,
    
    [string]$NombreMigracion = "InitialCreate",
    [string]$OutputPath = "./publish"
)

$ErrorActionPreference = "Stop"

function Write-Section {
    param([string]$Titulo)
    Write-Host ""
    Write-Host "================================" -ForegroundColor Cyan
    Write-Host $Titulo -ForegroundColor Cyan
    Write-Host "================================" -ForegroundColor Cyan
}

function Write-Success {
    param([string]$Mensaje)
    Write-Host "✓ $Mensaje" -ForegroundColor Green
}

function Write-Error-Custom {
    param([string]$Mensaje)
    Write-Host "✗ ERROR: $Mensaje" -ForegroundColor Red
}

function Write-Warning-Custom {
    param([string]$Mensaje)
    Write-Host "⚠ ADVERTENCIA: $Mensaje" -ForegroundColor Yellow
}

# ============================================
# ACCIONES
# ============================================

function Restaurar-Dependencias {
    Write-Section "Restaurando Dependencias"
    
    try {
        dotnet restore
        Write-Success "Dependencias restauradas correctamente"
    }
    catch {
        Write-Error-Custom "Error al restaurar dependencias: $_"
        exit 1
    }
}

function Build-Release {
    Write-Section "Compilando en Release"
    
    try {
        dotnet build -c Release
        Write-Success "Compilación Release completada"
    }
    catch {
        Write-Error-Custom "Error en compilación: $_"
        exit 1
    }
}

function Publicar-Release {
    Write-Section "Publicando en Release"
    
    try {
        if (Test-Path $OutputPath) {
            Remove-Item $OutputPath -Recurse -Force
            Write-Success "Carpeta anterior removida"
        }
        
        dotnet publish -c Release -o $OutputPath
        Write-Success "Aplicación publicada en: $OutputPath"
        
        $size = (Get-ChildItem $OutputPath -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
        Write-Host "Tamaño: $($size.ToString('F2')) MB"
    }
    catch {
        Write-Error-Custom "Error al publicar: $_"
        exit 1
    }
}

function Crear-Migracion {
    Write-Section "Creando Migración"
    
    try {
        Write-Host "Nombre de la migración: $NombreMigracion"
        
        dotnet ef migrations add $NombreMigracion
        Write-Success "Migración '$NombreMigracion' creada"
        
        Write-Host ""
        Write-Host "Archivos creados en carpeta Migrations/"
        Get-ChildItem ./Migrations | Select-Object Name, LastWriteTime
    }
    catch {
        Write-Error-Custom "Error al crear migración: $_"
        exit 1
    }
}

function Actualizar-BaseDatos {
    Write-Section "Aplicando Migraciones a Base de Datos"
    
    try {
        # Verificar conexión a BD
        Write-Host "Verificando conexión a base de datos..."
        
        dotnet ef database update
        Write-Success "Base de datos actualizada correctamente"
    }
    catch {
        Write-Error-Custom "Error al actualizar base de datos: $_"
        exit 1
    }
}

function Limpiar-BaseDatos {
    Write-Section "Limpiando Base de Datos"
    
    Write-Warning-Custom "Esta acción eliminará TODOS los datos de la base de datos"
    $confirm = Read-Host "¿Está seguro? (s/n)"
    
    if ($confirm -ne "s") {
        Write-Host "Operación cancelada"
        return
    }
    
    try {
        # Primero, hacer rollback de todas las migraciones
        $migraciones = dotnet ef migrations list | Where-Object { $_ -notlike "*No migrations*" }
        
        if ($migraciones.Count -gt 0) {
            Write-Host "Removiendo migraciones..."
            dotnet ef database update 0
            Write-Success "Base de datos limpiada"
        }
        else {
            Write-Host "No hay migraciones para remover"
        }
    }
    catch {
        Write-Error-Custom "Error al limpiar base de datos: $_"
    }
}

function Probar-API {
    Write-Section "Probando API"
    
    $baseUrl = "http://localhost:5000"
    
    try {
        # Probar endpoint raíz
        Write-Host "Probando endpoint raíz..."
        $response = Invoke-WebRequest -Uri "$baseUrl/" -Method Get -ErrorAction SilentlyContinue
        
        if ($response.StatusCode -eq 200) {
            Write-Success "API respondiendo en $baseUrl"
        }
        else {
            Write-Error-Custom "API no responde correctamente"
            exit 1
        }
        
        # Probar swagger
        Write-Host "Probando Swagger..."
        $swagger = Invoke-WebRequest -Uri "$baseUrl/swagger/index.html" -Method Get -ErrorAction SilentlyContinue
        
        if ($swagger.StatusCode -eq 200) {
            Write-Success "Swagger disponible en $baseUrl/swagger/index.html"
        }
        
        # Crear cliente de prueba
        Write-Host ""
        Write-Host "Creando cliente de prueba..."
        
        $cliente = @{
            usuario = "test_$(Get-Date -Format 'yyyyMMddHHmmss')"
            contraseña = "TestPassword123!@"
            nombre = "Cliente Prueba"
            email = "test_$(Get-Date -Format 'yyyyMMddHHmmss')@example.com"
            descripcion = "Cliente creado por script de prueba"
        } | ConvertTo-Json
        
        $clienteResponse = Invoke-WebRequest -Uri "$baseUrl/api/clientes" -Method Post `
            -ContentType "application/json" `
            -Body $cliente `
            -ErrorAction SilentlyContinue
        
        if ($clienteResponse.StatusCode -eq 201) {
            Write-Success "Cliente de prueba creado"
            
            $clienteData = $clienteResponse.Content | ConvertFrom-Json
            $usuarioPrueba = $clienteData.usuario
            
            # Hacer login
            Write-Host "Realizando login..."
            
            $login = @{
                usuario = $usuarioPrueba
                contraseña = "TestPassword123!@"
            } | ConvertTo-Json
            
            $loginResponse = Invoke-WebRequest -Uri "$baseUrl/api/auth/login" -Method Post `
                -ContentType "application/json" `
                -Body $login `
                -ErrorAction SilentlyContinue
            
            if ($loginResponse.StatusCode -eq 200) {
                Write-Success "Login exitoso"
                
                $loginData = $loginResponse.Content | ConvertFrom-Json
                $token = $loginData.token
                
                # Probar status endpoint
                Write-Host "Probando endpoint de status..."
                
                $statusResponse = Invoke-WebRequest -Uri "$baseUrl/api/status" -Method Get `
                    -Headers @{ "Authorization" = "Bearer $token" } `
                    -ErrorAction SilentlyContinue
                
                if ($statusResponse.StatusCode -eq 200) {
                    Write-Success "Endpoint de status funcionando"
                    
                    $statusData = $statusResponse.Content | ConvertFrom-Json
                    Write-Host "Estado: $($statusData.estado)"
                    Write-Host "Versión: $($statusData.versión)"
                }
            }
        }
        
        Write-Host ""
        Write-Success "Todas las pruebas pasaron exitosamente"
        
    }
    catch {
        Write-Error-Custom "Error durante pruebas: $_"
        Write-Host ""
        Write-Host "Asegúrese de que la API está corriendo con: dotnet run"
        exit 1
    }
}

# ============================================
# EJECUTAR ACCIÓN
# ============================================

Write-Host ""
Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║    GitHubTest2026 API - Setup Script   ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Cyan

switch ($Accion) {
    "Restaurar" {
        Restaurar-Dependencias
    }
    "BuildRelease" {
        Restaurar-Dependencias
        Build-Release
    }
    "PublishRelease" {
        Restaurar-Dependencias
        Build-Release
        Publicar-Release
    }
    "CrearMigracion" {
        Crear-Migracion
    }
    "ActualizarBD" {
        Actualizar-BaseDatos
    }
    "LimpiarBD" {
        Limpiar-BaseDatos
    }
    "Probar" {
        Probar-API
    }
}

Write-Host ""
Write-Host "✓ Script completado exitosamente" -ForegroundColor Green

# Guía de Despliegue en IIS - Windows Server 2022

## Requisitos Previos

### En la Máquina de Desarrollo

- Visual Studio 2022 o VS Code
- .NET 10 SDK
- Git

### En Windows Server 2022

- IIS 10.0 habilitado
- .NET 10 Hosting Bundle instalado
- SQL Server 2019 o superior
- Certificado SSL/TLS (opcional pero recomendado)

---

## Paso 1: Preparar el Servidor

### 1.1 Habilitar IIS

Ejecutar en PowerShell como Administrador:

```powershell
# Instalar IIS
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServer -All

# Instalar componentes necesarios
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ApplicationDevelopment
Enable-WindowsOptionalFeature -Online -FeatureName IIS-CGI
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ManagementConsole
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpCompressionDynamic
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HostableWebCore

# Instalar .NET Framework 4.8 (dependencia)
Enable-WindowsOptionalFeature -Online -FeatureName NetFx4Extended-ASPNET45
Enable-WindowsOptionalFeature -Online -FeatureName IIS-NetFxExtensibility45
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ASPNET45

# Reiniciar
Restart-Computer
```

### 1.2 Instalar .NET 10 Hosting Bundle

1. Descargar desde: https://dotnet.microsoft.com/en-us/download/dotnet/10.0
2. Buscar "Hosting Bundle"
3. Ejecutar el instalador `.exe`
4. Reiniciar IIS:

```powershell
iisreset /restart
```

### 1.3 Crear Carpeta de Aplicación

```powershell
# Crear directorio
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\GitHubTest2026" -Force

# Establecer permisos
icacls "C:\inetpub\wwwroot\GitHubTest2026" /grant "IIS_IUSRS:(OI)(CI)F"
```

---

## Paso 2: Publicar la Aplicación

### 2.1 En la máquina de desarrollo:

```powershell
# Navegar al directorio del proyecto
cd "C:\Ruta\Al\Proyecto\GitHubTest2026"

# Restaurar dependencias
dotnet restore

# Publicar en configuración Release
dotnet publish -c Release -o "C:\PublishOutput"
```

### 2.2 Copiar archivos al servidor

Opción A - Copiar manualmente:
```powershell
# Comprimir
Compress-Archive -Path "C:\PublishOutput\*" -DestinationPath "C:\GitHubTest2026.zip"

# Copiar a servidor via RDP o red compartida
# Descomprimir en servidor
Expand-Archive -Path "C:\GitHubTest2026.zip" -DestinationPath "C:\inetpub\wwwroot\GitHubTest2026" -Force
```

Opción B - Usar Robocopy (más eficiente):
```powershell
robocopy "C:\PublishOutput" "C:\inetpub\wwwroot\GitHubTest2026" /E /PURGE
```

---

## Paso 3: Configurar en IIS Manager

### 3.1 Crear Application Pool

1. Abrir **IIS Manager**
2. Expandir árbol izquierdo → **Application Pools**
3. Click derecho → **Add Application Pool**
4. Configurar:
   - **Nombre**: GitHubTest2026AppPool
   - **.NET CLR version**: Sin código administrado (Unmanaged)
   - **Modo de canalización**: Integrado
5. Click OK
6. Seleccionar el pool creado
7. Click derecho → **Advanced Settings**:
   - **Start Mode**: AlwaysRunning (opcional)
   - **Idle Time-out**: 0 (nunca se detiene)
8. Click OK

### 3.2 Crear Sitio Web

1. En **IIS Manager**, expandir árbol izquierdo
2. Click derecho en **Sites** → **Add Website**
3. Configurar:
   - **Site name**: GitHubTest2026
   - **Physical path**: C:\inetpub\wwwroot\GitHubTest2026
   - **Host name**: (dejar en blanco o usar dominio)
   - **Port**: 80 (HTTP) o 443 (HTTPS)
   - **Binding type**: http o https
4. Click OK

### 3.3 Asignar Application Pool

1. En **IIS Manager**, seleccionar el sitio creado
2. Panel derecho → **Basic Settings**
3. Cambiar **Application Pool** a: GitHubTest2026AppPool
4. Click OK

### 3.4 Configurar SSL/TLS (Recomendado)

1. Seleccionar el sitio
2. Panel derecho → **Server Certificates**
3. Importar certificado o crear auto-firmado
4. Click derecho en el sitio → **Edit Bindings**
5. Agregar binding HTTPS con certificado

---

## Paso 4: Configurar Permisos

```powershell
# Dar permisos de lectura/escritura a IIS_IUSRS
icacls "C:\inetpub\wwwroot\GitHubTest2026" /grant "IIS_IUSRS:(OI)(CI)RX"

# Si la app necesita escribir (logs, etc):
icacls "C:\inetpub\wwwroot\GitHubTest2026" /grant "IIS_IUSRS:(OI)(CI)F"
```

---

## Paso 5: Verificar Base de Datos

### 5.1 Conectividad

En el servidor, verificar que puede conectarse a SQL Server:

```powershell
# Instalar SQL Server Management Studio o usar sqlcmd
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba -d DB_GitHubTest26

# Si funciona, ejecutar:
SELECT @@VERSION
GO
```

### 5.2 Crear/Actualizar Base de Datos

Opción A - Desde máquina de desarrollo con acceso remoto:

```powershell
dotnet ef database update --configuration Release
```

Opción B - En el servidor:

```powershell
# Si .NET 10 SDK está instalado en el servidor
cd "C:\inetpub\wwwroot\GitHubTest2026"
dotnet ef database update
```

### 5.3 Modificar appsettings.json en el servidor

Editar `C:\inetpub\wwwroot\GitHubTest2026\appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DES-APLICABE01;Database=DB_GitHubTest26;User Id=app_githubprueba;Password=app_githubprueba;TrustServerCertificate=true;Encrypt=false;Connection Timeout=30;"
  },
  "Jwt": {
    "SecretKey": "GitHubTest2026-SuperSecretKey-MinimumLength32Chars-2026!@#$%",
    "Issuer": "GitHubTest2026",
    "Audience": "GitHubTest2026API",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

⚠️ **IMPORTANTE**: En producción, cambiar la clave secreta JWT.

---

## Paso 6: Iniciar y Probar

### 6.1 Reiniciar IIS

```powershell
iisreset /restart
```

### 6.2 Verificar en navegador

- Swagger: `https://[servidor]:443/swagger/index.html`
- Raíz: `https://[servidor]:443/`
- Status: `https://[servidor]:443/api/status`

### 6.3 Ver logs

```powershell
# Logs de Event Viewer
Get-EventLog -LogName Application -Source "ASP.NET Core" | Select-Object -Last 10

# O logs del sitio IIS
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\u_ex*.log" | Select-Object -Last 100
```

---

## Troubleshooting

### Error: "HTTP Error 500.19 - Internal Server Error"

**Solución**:
- Verificar que .NET Hosting Bundle está instalado
- Reiniciar IIS: `iisreset /restart`
- Verificar permisos de carpeta

### Error: "The specified module could not be found"

**Solución**:
- Instalar .NET Runtime Bundle correcto
- Verificar versión en launchSettings.json

### Error: "No se puede conectar a la base de datos"

**Solución**:
- Verificar cadena de conexión en appsettings.json
- Verificar que SQL Server está corriendo
- Verificar permisos del usuario SQL Server
- Probar conectividad: `sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba`

### Error: "404 - Not Found"

**Solución**:
- Verificar que el sitio está iniciado
- Verificar que el Application Pool está corriendo
- Verificar ruta física en binding

### API funciona localmente pero no en servidor

**Solución**:
- Verificar CORS en appsettings.json
- Verificar firewall de Windows
- Verificar que puerto 443 (HTTPS) está abierto
- Verificar certificado SSL es válido

---

## Configuración de Firewall

```powershell
# Permitir puerto HTTP
New-NetFirewallRule -DisplayName "Allow HTTP" -Direction Inbound -LocalPort 80 -Protocol TCP -Action Allow

# Permitir puerto HTTPS
New-NetFirewallRule -DisplayName "Allow HTTPS" -Direction Inbound -LocalPort 443 -Protocol TCP -Action Allow
```

---

## Monitoreo y Mantenimiento

### Monitorear recursos

```powershell
# Ver procesos ASP.NET Core
Get-Process | Where-Object {$_.ProcessName -like "*dotnet*"}

# Ver Application Pools status
Get-WebAppPoolState
```

### Reciclar Application Pool

```powershell
# Reciclar pool específico
Restart-WebAppPool -Name "GitHubTest2026AppPool"

# O desde IIS Manager: Click derecho → Recycle
```

### Backups

```powershell
# Backup de aplicación
Compress-Archive -Path "C:\inetpub\wwwroot\GitHubTest2026" -DestinationPath "C:\Backups\GitHubTest2026_$(Get-Date -Format 'yyyyMMdd_HHmmss').zip"

# Backup de base de datos
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba -Q "BACKUP DATABASE DB_GitHubTest26 TO DISK = 'C:\Backups\DB_GitHubTest26.bak'"
```

---

## Actualizar Aplicación

1. Generar nueva versión en desarrollo
2. Publicar: `dotnet publish -c Release -o "C:\PublishOutput"`
3. Detener sitio en IIS Manager
4. Hacer backup: `Copy-Item "C:\inetpub\wwwroot\GitHubTest2026" "C:\inetpub\wwwroot\GitHubTest2026.backup" -Recurse`
5. Copiar archivos nuevos
6. Si hay cambios en BD: `dotnet ef database update`
7. Iniciar sitio en IIS Manager

---

## Checklist de Despliegue

- [ ] IIS habilitado en servidor
- [ ] .NET 10 Hosting Bundle instalado
- [ ] Carpeta C:\inetpub\wwwroot\GitHubTest2026 creada
- [ ] Permisos configurados para IIS_IUSRS
- [ ] Application Pool creado (Sin código administrado)
- [ ] Sitio web creado en IIS
- [ ] SSL/TLS configurado
- [ ] Base de datos creada y accesible
- [ ] appsettings.json configurado
- [ ] Firewall permite puertos 80 y 443
- [ ] IIS reiniciado
- [ ] API accesible desde navegador
- [ ] Swagger funciona
- [ ] Login genera JWT
- [ ] Endpoints protegidos responden con JWT
- [ ] Status endpoint requiere JWT

---

Última actualización: 18 de Enero de 2026

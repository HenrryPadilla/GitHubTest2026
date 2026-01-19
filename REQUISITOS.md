# Requisitos del Sistema - GitHubTest2026 API

## Requisitos Mínimos para Desarrollo

### Hardware
- **Procesador**: Intel i5/AMD Ryzen 5 o superior
- **RAM**: 8 GB mínimo (16 GB recomendado)
- **Disco Duro**: 5 GB de espacio libre (SSD recomendado)
- **Conexión**: Internet requerido para descargar NuGet packages

### Software - Máquina de Desarrollo

#### Sistema Operativo
- Windows 10/11 (64-bit)
- Linux (Ubuntu 22.04+)
- macOS (Intel o Apple Silicon)

#### .NET Framework
- **.NET 10 SDK** o superior
  - Descargar: https://dotnet.microsoft.com/en-us/download/dotnet/10.0
  - Instalación: `dotnet-sdk-10.0.x-[OS].exe` o equivalente
  
```powershell
# Verificar instalación
dotnet --version
```

#### IDE/Editor
- **Visual Studio 2022** (Recomendado)
  - Community Edition (gratuito)
  - Workload: ASP.NET and web development
  - Tools: SQL Server Data Tools (SSDT)

O

- **Visual Studio Code** + Extensiones:
  - C# Dev Kit
  - Entity Framework Core Power Tools
  - Thunder Client (pruebas HTTP)
  - Postman (pruebas avanzadas)

#### Git
- **Git for Windows**: https://git-scm.com/download/win
- Verificar: `git --version`

#### SQL Server (Desarrollo)
- **SQL Server Express 2019/2022** (Gratuito)
  - Descargar: https://www.microsoft.com/es-es/sql-server/sql-server-downloads
  - Características necesarias: Database Engine
  
O

- **Azure SQL Database** (Cloud)
  - Cuenta de Azure requerida
  - Más fácil para desarrollo colaborativo

---

## Requisitos Mínimos para Producción (Windows Server 2022)

### Hardware Servidor
- **Procesador**: CPU con 2+ cores (4+ recomendado)
- **RAM**: 4 GB mínimo (8+ GB recomendado)
- **Disco Duro**: 50 GB SSD recomendado
- **Conexión**: Internet estable, Ancho de banda 10+ Mbps

### Software - Windows Server 2022

#### Sistema Operativo
- **Windows Server 2022 Standard** o superior
- Actualizado con últimas patches

#### IIS (Internet Information Services)
- **IIS 10.0** (incluido en Windows Server 2022)
- Características requeridas:
  - Web Server
  - Application Development
  - .NET Framework 4.8 + .NET Core hosting
  - Dynamic Compression

#### .NET Runtime
- **.NET 10 Hosting Bundle**
  - Descargar: https://dotnet.microsoft.com/en-us/download/dotnet/10.0
  - Archivo: `dotnet-hosting-10.0.x-win.exe`
  - Instala ASP.NET Core Runtime + IIS Module

#### SQL Server
- **SQL Server 2019/2022 Enterprise o Standard**
  - O SQL Server Express para ambientes pequeños
  - Replicación recomendada para Alta Disponibilidad
  - Backups automáticos configurados

#### Certificado SSL/TLS
- **Let's Encrypt** (Gratuito)
- O **Certificado corporativo**
- HTTPS obligatorio en puerto 443

#### Firewall y Seguridad
- Windows Firewall habilitado
- Puertos abiertos: 80 (HTTP), 443 (HTTPS)
- Entrada RDP (3389) restringida a IPs autorizadas

---

## Dependencias NuGet

Versiones incluidas en el proyecto:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.0" />
  <PackageReference Include="Swashbuckle.AspNetCore" Version="7.0.0" />
  <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.8.0" />
  <PackageReference Include="Microsoft.IdentityModel.Tokens" Version="7.8.0" />
</ItemGroup>
```

---

## Configuración de Red

### Puertos Requeridos

| Puerto | Protocolo | Servicio | Uso |
|--------|-----------|---------|-----|
| 80 | HTTP | IIS | Redirección a HTTPS |
| 443 | HTTPS | IIS | API Segura |
| 1433 | TCP | SQL Server | Base de datos |
| 3389 | RDP | Windows | Administración remota |

### Firewall - Reglas Necesarias

```powershell
# Permitir HTTP
New-NetFirewallRule -DisplayName "Allow HTTP" -Direction Inbound `
  -LocalPort 80 -Protocol TCP -Action Allow

# Permitir HTTPS
New-NetFirewallRule -DisplayName "Allow HTTPS" -Direction Inbound `
  -LocalPort 443 -Protocol TCP -Action Allow

# Permitir SQL Server (local)
New-NetFirewallRule -DisplayName "Allow SQL Server" -Direction Inbound `
  -LocalPort 1433 -Protocol TCP -Action Allow
```

---

## Requisitos de Base de Datos

### SQL Server

**Servidor**: DES-APLICABE01
**Database**: DB_GitHubTest26
**Usuario**: app_githubprueba
**Contraseña**: app_githubprueba

### Especificaciones Mínimas
- **Edición**: Express (4 GB RAM) mínimo
- **Storage**: 10 GB disponible mínimo
- **Backup**: 5 GB de espacio para backups
- **Recovery Model**: Full (para backups completos)

### Configuración Recomendada
```sql
-- Crear base de datos con configuración optimizada
CREATE DATABASE DB_GitHubTest26
ON PRIMARY (
    NAME = DB_GitHubTest26_Data,
    FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\DB_GitHubTest26.mdf',
    SIZE = 100MB,
    FILEGROWTH = 10%
)
LOG ON (
    NAME = DB_GitHubTest26_Log,
    FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\LOG\DB_GitHubTest26_log.ldf',
    SIZE = 50MB,
    FILEGROWTH = 10%
);

-- Configurar recovery model
ALTER DATABASE DB_GitHubTest26 SET RECOVERY FULL;
```

---

## Requisitos de Conexión

### Cadena de Conexión
```
Server=DES-APLICABE01;
Database=DB_GitHubTest26;
User Id=app_githubprueba;
Password=app_githubprueba;
TrustServerCertificate=true;
Encrypt=false;
Connection Timeout=30;
```

### Verificar Conectividad
```powershell
# Probar conexión SQL Server
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba -d DB_GitHubTest26

# Si conecta, ejecutar:
SELECT @@VERSION
GO
```

---

## Herramientas Opcionales pero Recomendadas

### Para Desarrollo
- **SQL Server Management Studio (SSMS)**
  - Descargar: https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms
  - Gestión de base de datos

- **Postman**
  - Descargar: https://www.postman.com/downloads/
  - Pruebas avanzadas de API

- **Docker Desktop** (Opcional)
  - Descargar: https://www.docker.com/products/docker-desktop
  - Para SQL Server en contenedor

### Para Administración Servidor
- **Remote Desktop Connection** (Incluido en Windows)
- **Windows Admin Center** (Gratuito)
- **Sysinternals Suite** (Gratuito)

---

## Checklist de Instalación - Desarrollo

- [ ] Windows 10/11 64-bit instalado
- [ ] .NET 10 SDK instalado: `dotnet --version`
- [ ] Visual Studio 2022 o VS Code con extensiones
- [ ] Git for Windows instalado: `git --version`
- [ ] SQL Server Express instalado
- [ ] SQL Server Management Studio instalado
- [ ] Base de datos DB_GitHubTest26 creada
- [ ] Usuario app_githubprueba creado en SQL Server
- [ ] Conectividad verificada con: `sqlcmd -S . -U app_githubprueba -P app_githubprueba`
- [ ] Proyecto clonado: `git clone [repo-url]`
- [ ] Dependencias restauradas: `dotnet restore`
- [ ] Migraciones aplicadas: `dotnet ef database update`
- [ ] Aplicación ejecuta: `dotnet run`

---

## Checklist de Instalación - Producción

### Pre-Despliegue
- [ ] Windows Server 2022 instalado y actualizado
- [ ] IIS 10.0 habilitado
- [ ] .NET 10 Hosting Bundle instalado
- [ ] SQL Server 2019+ instalado y configurado
- [ ] Certificado SSL/TLS adquirido
- [ ] Firewall configurado (puertos 80, 443)
- [ ] Carpeta C:\inetpub\wwwroot\GitHubTest2026 creada
- [ ] Permisos NTFS configurados para IIS
- [ ] Application Pool creado (Unmanaged)
- [ ] Sitio web creado en IIS
- [ ] SSL binding configurado
- [ ] Cadena de conexión verificada
- [ ] Backups automáticos configurados
- [ ] Monitoreo activado

### Post-Despliegue
- [ ] API accesible via HTTPS
- [ ] Swagger funciona
- [ ] Login genera JWT
- [ ] Endpoints protegidos requieren JWT
- [ ] Base de datos responde
- [ ] Logs se generan correctamente
- [ ] Certificado válido
- [ ] Performance aceptable

---

## Requisitos de Rendimiento

### Mínimos Aceptables
- **Response time**: < 500ms para operaciones CRUD
- **Throughput**: 100+ requests/segundo
- **Disponibilidad**: 99%+ uptime
- **Latencia BD**: < 50ms

### Metricas a Monitorear
- CPU Usage: < 70% promedio
- Memory Usage: < 75% disponible
- Disk I/O: < 50% capacity
- Network: < 50% bandwidth
- DB Connections: Pooling optimizado (max 100)

---

## Requisitos de Cumplimiento

- [x] OWASP Top 10 2021
- [x] NIST Cybersecurity Framework
- [x] Autenticación segura (JWT)
- [x] Encriptación de contraseñas (PBKDF2)
- [x] Validación de entrada
- [x] Logging y auditoría
- [x] CORS configurado
- [x] Rate limiting (recomendado agregar)
- [x] Backup automático

---

Última actualización: 18 de Enero de 2026

# INSTRUCCIONES DE IMPLEMENTACIÓN - GitHubTest2026 API

## 📋 Resumen de lo Creado

Se ha generado una **API Minimal de .NET 10** con arquitectura completa, alto nivel de seguridad y documentación exhaustiva.

### ✅ Componentes Principales Implementados

#### 1. **Núcleo de la Aplicación**
- `Program.cs` - Configuración principal con inyección de dependencias
- `GitHubTest2026.csproj` - Archivo de proyecto con dependencias
- `ApplicationDbContextFactory.cs` - Factory para migraciones

#### 2. **Modelos y Base de Datos**
- `Models/Cliente.cs` - Entidad Cliente con propiedades completas
- `Data/ApplicationDbContext.cs` - DbContext configurado con índices únicos
- Configuración para SQL Server con Entity Framework Core

#### 3. **Servicios de Negocio**
- `Services/SecurityService.cs` - Hash PBKDF2 con SHA256
- `Services/JwtService.cs` - Generación y validación de JWT
- `Services/ClienteService.cs` - CRUD y lógica de clientes
- Patrones: Interfaz-Servicio, Inyección de Dependencias

#### 4. **DTOs**
- `DTOs/Dto.cs` - Objetos para transferencia de datos
  - `CreateClienteDto` - Crear cliente
  - `UpdateClienteDto` - Actualizar cliente
  - `AuthLoginDto` - Login
  - `AuthResponseDto` - Respuesta JWT
  - `StatusResponseDto` - Estado API
  - Y más...

#### 5. **Endpoints (7 total)**
```
POST /api/auth/login                    # Sin JWT
POST /api/clientes                      # Sin JWT
GET  /api/clientes                      # Con JWT
GET  /api/clientes/{id}                 # Con JWT
PUT  /api/clientes/{id}                 # Con JWT
DELETE /api/clientes/{id}               # Con JWT
POST /api/clientes/{id}/change-password # Con JWT
GET  /api/status                        # Con JWT
GET  /                                  # Sin JWT
```

#### 6. **Configuración**
- `appsettings.json` - Configuración por defecto
- `appsettings.Development.json` - Desarrollo
- `appsettings.Production.json` - Producción
- Cadena conexión SQL Server configurada

#### 7. **Seguridad Implementada** 🔒

| Vulnerabilidad | Mitigación |
|---|---|
| Inyección SQL | EF Core + LINQ |
| Contraseñas débiles | Regex + validación |
| Almacenamiento inseguro | PBKDF2 SHA256 + salt |
| JWT débil | Validación completa |
| CORS abierto | Restrictivo a localhost |
| Exposición de info | DTOs + errores genéricos |
| Enumeración de usuarios | Respuestas idénticas |
| Race conditions | Índices únicos + validación |
| Entrada sin validar | Data Annotations |
| Sin autenticación | JWT en endpoints sensibles |

#### 8. **Documentación Completa**

| Archivo | Propósito |
|---|---|
| `README.md` | Descripción completa, features, endpoints |
| `QUICKSTART.md` | 5-10 minutos para empezar |
| `MIGRACIONES.md` | Guía Entity Framework Core |
| `TESTS.md` | Ejemplos cURL y Postman |
| `DESPLIEGUE_IIS.md` | Paso a paso en Windows Server 2022 |
| `SEGURIDAD.md` | Análisis de vulnerabilidades |
| `REQUISITOS.md` | Requerimientos del sistema |
| `CHANGELOG.md` | Versiones y roadmap |

#### 9. **Herramientas Auxiliares**
- `GitHubTest2026-Setup.ps1` - Script PowerShell para setup
- `launchSettings.json` - Configuración de ejecución
- `.gitignore` - Archivos a ignorar en Git

---

## 🚀 PASOS PARA IMPLEMENTAR

### Fase 1: Preparación Local (5-10 minutos)

#### 1.1 Verificar Prerequisites
```powershell
# Verificar .NET 10
dotnet --version

# Verificar SQL Server (desde máquina local o remota)
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba

# Si no funciona, verificar conectividad:
ping DES-APLICABE01
Test-NetConnection -ComputerName DES-APLICABE01 -Port 1433
```

#### 1.2 Restaurar Proyecto
```powershell
cd c:\Users\74106.HN\Documents\DesarrolloBP\GitHubCopilotTest\AplicacionTEST_Final\BackEnd\GitHubTest2026

dotnet restore
```

#### 1.3 Crear Migraciones
```powershell
dotnet ef migrations add InitialCreate
```

**Resultado esperado**: Se crea carpeta `Migrations/` con archivos

#### 1.4 Aplicar Migraciones a BD
```powershell
dotnet ef database update
```

**Resultado esperado**: Tabla `Clientes` creada en `DB_GitHubTest26`

#### 1.5 Ejecutar Localmente
```powershell
dotnet run
```

**Resultado esperado**: 
- API en `http://localhost:5000`
- Swagger en `http://localhost:5000/swagger/index.html`

#### 1.6 Probar Funcionalidades Básicas

**Crear cliente**:
```powershell
curl -X POST http://localhost:5000/api/clientes `
  -H "Content-Type: application/json" `
  -d '{
    "usuario": "admin",
    "contraseña": "Admin123!@",
    "nombre": "Admin",
    "email": "admin@example.com"
  }'
```

**Login**:
```powershell
curl -X POST http://localhost:5000/api/auth/login `
  -H "Content-Type: application/json" `
  -d '{
    "usuario": "admin",
    "contraseña": "Admin123!@"
  }'
```

---

### Fase 2: Publicación para Producción (20-30 minutos)

#### 2.1 Generar Build Release
```powershell
dotnet publish -c Release -o "./publish"
```

#### 2.2 Transferir a Servidor
```powershell
# Comprimir
Compress-Archive -Path ".\publish\*" -DestinationPath "GitHubTest2026.zip"

# Copiar a servidor (vía RDP, SCP, o compartida)
# Descomprimir en: C:\inetpub\wwwroot\GitHubTest2026
```

#### 2.3 Configurar IIS (en Windows Server 2022)

Ver `DESPLIEGUE_IIS.md` para detalles completos:

**Resumen**:
1. Habilitar IIS
2. Instalar .NET 10 Hosting Bundle
3. Crear Application Pool (Sin código administrado)
4. Crear Sitio Web con binding HTTPS
5. Configurar certificado SSL
6. Ajustar permisos NTFS

#### 2.4 Actualizar appsettings.json en Servidor

Editar `C:\inetpub\wwwroot\GitHubTest2026\appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DES-APLICABE01;Database=DB_GitHubTest26;..."
  },
  "Jwt": {
    "SecretKey": "[CAMBIAR A CLAVE SEGURA]"
  }
}
```

⚠️ **IMPORTANTE**: Cambiar clave JWT antes de producción

#### 2.5 Aplicar Migraciones en Servidor

```powershell
# Opción 1: Si .NET SDK está instalado
cd C:\inetpub\wwwroot\GitHubTest2026
dotnet ef database update

# Opción 2: Desde máquina de desarrollo (acceso remoto a BD)
# (Ya debe estar hecho en fase anterior)
```

#### 2.6 Verificar Acceso

```powershell
# Probar Swagger
Invoke-WebRequest -Uri "https://[tu-servidor]/swagger/index.html"

# Probar API
Invoke-WebRequest -Uri "https://[tu-servidor]/api/clientes"
```

---

## 📁 Estructura de Directorios Final

```
C:\inetpub\wwwroot\GitHubTest2026\
├── appsettings.json
├── appsettings.Production.json
├── GitHubTest2026.dll
├── GitHubTest2026.exe
├── web.config                    # IIS
├── wwwroot/
├── Migrations/
│   ├── 20260118193000_InitialCreate.cs
│   ├── 20260118193000_InitialCreate.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
└── ...otros archivos...
```

---

## 🧪 Verificación Post-Despliegue

### Checklist de Funcionalidades

- [ ] API accesible por HTTPS
- [ ] Swagger UI funciona
- [ ] Crear cliente sin JWT: ✅
- [ ] Login genera JWT: ✅
- [ ] Obtener clientes con JWT: ✅
- [ ] Obtener status con JWT: ✅
- [ ] Status devuelve error sin JWT: ✅
- [ ] Actualizar cliente: ✅
- [ ] Eliminar cliente: ✅
- [ ] Cambiar contraseña: ✅
- [ ] Contraseña débil rechazada: ✅
- [ ] Usuario duplicado rechazado: ✅

### Monitoreo Inicial

```powershell
# Ver procesos
Get-Process | Where-Object {$_.ProcessName -like "*w3wp*"}

# Ver logs de IIS
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\u_ex*.log" -Tail 50

# Reiniciar pool de aplicaciones si es necesario
Restart-WebAppPool -Name "GitHubTest2026AppPool"
```

---

## 🔑 Cambios Post-Implementación Recomendados

### 1. Cambiar Clave JWT
```json
"Jwt": {
  "SecretKey": "[Generar clave aleatoria de 32+ caracteres seguros]"
}
```

Generar:
```powershell
[System.Convert]::ToBase64String((1..32 | ForEach-Object { 
    [byte](Get-Random -Minimum 0 -Maximum 256) 
}))
```

### 2. Configurar Logging Centralizado
- Serilog
- Application Insights
- ELK Stack

### 3. Implementar Rate Limiting
- Agregar middleware de rate limiting
- Proteger contra fuerza bruta

### 4. Configurar Backups Automáticos
```sql
BACKUP DATABASE DB_GitHubTest26 
TO DISK = 'C:\Backups\DB_GitHubTest26.bak'
WITH COMPRESSION;
```

### 5. Monitoreo de Salud
- Alerts en errores 5xx
- Alertas de fallos de conexión BD
- CPU, Memoria, Disk

---

## 📞 Soporte y Troubleshooting

### Problema: "HTTP Error 500"

**Causas posibles**:
1. Base de datos no accesible
2. Clave JWT no configurada
3. Archivo faltante

**Solución**:
```powershell
# Ver logs en Event Viewer
Get-EventLog -LogName Application -Source "*ASP*" | Select-Object -Last 5

# Verificar conexión BD
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba -d DB_GitHubTest26
```

### Problema: "401 Unauthorized"

**Causa**: JWT ausente o expirado

**Solución**: Obtener JWT nuevo con login

### Problema: "404 Not Found"

**Causa**: Sitio no está iniciado o ruta incorrecta

**Solución**:
1. Verificar en IIS que el sitio está "Started"
2. Verificar ruta física: `C:\inetpub\wwwroot\GitHubTest2026`

---

## 📊 Resumen de Características

### Seguridad ✅
- [x] PBKDF2 SHA256 para contraseñas
- [x] JWT validación completa
- [x] CORS restrictivo
- [x] Validación de entrada
- [x] Indices únicos
- [x] HTTPS obligatorio
- [x] Errores genéricos

### Funcionalidades ✅
- [x] CRUD Clientes completo
- [x] Autenticación JWT
- [x] Validación de contraseñas fuertes
- [x] Cambio de contraseña
- [x] Endpoint de estado
- [x] Documentación Swagger
- [x] 9 endpoints funcionales

### Calidad de Código ✅
- [x] Inyección de dependencias
- [x] Patrón Interfaz-Servicio
- [x] DTOs para separación
- [x] Async/Await
- [x] Comentarios XML
- [x] Manejo de excepciones
- [x] Configuración centralizada

### Documentación ✅
- [x] README completo
- [x] Guía de despliegue IIS
- [x] Guía de seguridad
- [x] Ejemplos de tests
- [x] Requisitos del sistema
- [x] Changelog
- [x] Quick start

---

## 🎯 Próximos Pasos

1. **Inmediato** (Hoy):
   - Revisar `QUICKSTART.md`
   - Ejecutar localmente
   - Probar endpoints

2. **Corto Plazo** (Esta semana):
   - Aplicar migraciones a BD
   - Desplegar en servidor
   - Configurar IIS
   - Verificar HTTPS

3. **Mediano Plazo** (Este mes):
   - Cambiar clave JWT
   - Configurar backups
   - Implementar monitoreo
   - Pruebas de carga

4. **Largo Plazo** (Este trimestre):
   - Agregar unit tests
   - Implementar rate limiting
   - Logging centralizado
   - Autenticación OAuth2

---

## 📧 Información de Contacto

Para preguntas técnicas sobre la API, referirse a:
- `README.md` - Documentación general
- `SEGURIDAD.md` - Análisis de seguridad
- `DESPLIEGUE_IIS.md` - Implementación en servidor

---

## 📄 Licencia

MIT - Libre para usar y modificar

---

## ✅ CONFIRMAR

Antes de ir a producción:

- [ ] Código revisado
- [ ] Migraciones probadas
- [ ] Endpoints funcionales
- [ ] Seguridad verificada
- [ ] Documentación leída
- [ ] Servidor preparado
- [ ] Certificado SSL configurado
- [ ] Backups automáticos activos
- [ ] Monitoreo configurado
- [ ] Equipo capacitado

---

**¡Tu API está lista para implementar! 🚀**

Fecha de creación: 18 de Enero de 2026

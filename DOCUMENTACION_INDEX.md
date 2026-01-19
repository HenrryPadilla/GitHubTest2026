# 📚 Índice de Documentación - GitHubTest2026 API

## Comienza Aquí 👈

**Nuevo en el proyecto?** Empieza por aquí en este orden:

1. **[QUICKSTART.md](./QUICKSTART.md)** ⚡ 
   - 5-10 minutos para tener la API corriendo
   - Comandos básicos
   - Primeras pruebas
   - **Tiempo**: 10 minutos

2. **[README.md](./README.md)** 📖
   - Descripción completa del proyecto
   - Características implementadas
   - Estructura de endpoints
   - Códigos de estado HTTP
   - **Tiempo**: 20 minutos

3. **[IMPLEMENTACION.md](./IMPLEMENTACION.md)** 🚀
   - Pasos para implementar (Fase 1 y 2)
   - Checklist pre-producción
   - Troubleshooting rápido
   - **Tiempo**: 15 minutos

---

## Documentación Técnica

### Para Desarrolladores

#### [MIGRACIONES.md](./MIGRACIONES.md)
- Crear migraciones Entity Framework Core
- Aplicar cambios a base de datos
- Revertir migraciones
- Troubleshooting de BD

#### [TESTS.md](./TESTS.md)
- Ejemplos de cURL para todos los endpoints
- Casos de uso y errores
- Requisitos de contraseña
- Importación en Postman

### Para Administradores

#### [DESPLIEGUE_IIS.md](./DESPLIEGUE_IIS.md)
- Instalación paso a paso en Windows Server 2022
- Configuración de IIS
- Certificado SSL/TLS
- Monitoreo y mantenimiento
- Scripts PowerShell útiles

#### [REQUISITOS.md](./REQUISITOS.md)
- Requisitos mínimos de hardware
- Software necesario (desarrollo vs. producción)
- Configuración de red y firewall
- Especificaciones de base de datos

### Para Seguridad

#### [SEGURIDAD.md](./SEGURIDAD.md)
- Análisis de 12 vulnerabilidades mitigadas
- Detalles técnicos de cada protección
- Recomendaciones para producción
- Cumplimiento de estándares (OWASP, NIST)
- Checklist de seguridad

---

## Referencia Rápida

### Comandos Más Usados

```powershell
# Desarrollo
dotnet restore          # Descargar dependencias
dotnet build           # Compilar
dotnet run             # Ejecutar

# Base de datos
dotnet ef migrations add InitialCreate  # Crear migración
dotnet ef database update               # Aplicar migraciones

# Publicación
dotnet publish -c Release -o ./publish  # Compilar para producción

# Testing
.\GitHubTest2026-Setup.ps1 -Accion "Probar"  # Ejecutar pruebas
```

### Endpoints Principales

```
# Sin JWT (Público)
POST   /api/clientes              # Crear cliente
POST   /api/auth/login            # Obtener JWT
GET    /                          # Info de API

# Con JWT (Protegido)
GET    /api/clientes              # Listar clientes
GET    /api/clientes/{id}         # Obtener cliente
PUT    /api/clientes/{id}         # Actualizar cliente
DELETE /api/clientes/{id}         # Eliminar cliente
POST   /api/clientes/{id}/change-password  # Cambiar contraseña
GET    /api/status                # Estado de API
```

### Configuración Importante

| Parámetro | Valor | Ubicación |
|---|---|---|
| Base de datos | DB_GitHubTest26 | appsettings.json |
| Servidor BD | DES-APLICABE01 | appsettings.json |
| Usuario BD | app_githubprueba | appsettings.json |
| JWT Expiración | 60 minutos | appsettings.json |
| Puerto desarrollo | 5000 | launchSettings.json |

---

## Flujos Comunes

### Agregar Nueva Funcionalidad

1. Crear modelo en `Models/`
2. Crear DTO en `DTOs/`
3. Crear servicio en `Services/`
4. Agregar DbSet en `ApplicationDbContext.cs`
5. Crear migración: `dotnet ef migrations add NombreCambio`
6. Aplicar: `dotnet ef database update`
7. Agregar endpoints en `Program.cs`
8. Documentar en `README.md`

### Cambiar Base de Datos (Revertir Cambios)

```powershell
# Revertir última migración
dotnet ef database update [MigracionAnterior]

# O resetear todo
dotnet ef database update 0  # Elimina todas las tablas
dotnet ef database update    # Recrea desde cero
```

### Desplegar Cambios en Producción

1. Probar localmente: `dotnet run`
2. Compilar Release: `dotnet publish -c Release`
3. Backup de archivos actuales en servidor
4. Copiar nuevos archivos
5. Si hay cambios de BD: `dotnet ef database update` en servidor
6. Reiniciar Application Pool en IIS

---

## Solución de Problemas

### Errores Frecuentes

| Error | Causa | Solución |
|---|---|---|
| "Module not found" | .NET no instalado | Ver REQUISITOS.md |
| "Connection failed" | BD no accesible | Verificar appsettings.json |
| "401 Unauthorized" | JWT ausente/inválido | Hacer login primero |
| "404 Not Found" | Endpoint no existe | Ver TESTS.md para rutas |
| "Password too weak" | Contraseña débil | Usar: Palabra123!@ |
| "User already exists" | Usuario duplicado | Usar otro usuario |

### Verificar Estado

```powershell
# ¿Está corriendo?
Get-Process dotnet

# ¿Conecta a BD?
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba

# ¿Qué versión de .NET?
dotnet --version

# ¿Migraciones aplicadas?
dotnet ef migrations list
```

---

## Archivos del Proyecto

### Estructura Principal

```
GitHubTest2026/
├── Program.cs                    # ⭐ Punto de entrada
├── GitHubTest2026.csproj        # Configuración del proyecto
├── ApplicationDbContextFactory.cs # Factory para migraciones
│
├── Models/
│   └── Cliente.cs               # Entidad principal
│
├── Data/
│   └── ApplicationDbContext.cs   # DbContext
│
├── Services/
│   ├── SecurityService.cs        # Hash de contraseñas
│   ├── JwtService.cs             # Autenticación JWT
│   └── ClienteService.cs         # Lógica de negocio
│
├── DTOs/
│   └── Dto.cs                    # Transfer objects
│
├── Migrations/                   # Generado automáticamente
│   └── *InitialCreate.cs
│
├── Properties/
│   └── launchSettings.json       # Configuración de ejecución
│
└── appsettings*.json             # Configuración
    ├── appsettings.json          # Base
    ├── appsettings.Development.json
    └── appsettings.Production.json
```

### Documentación

```
GitHubTest2026/
├── README.md                 # ⭐ Documentación principal
├── QUICKSTART.md            # Inicio rápido
├── IMPLEMENTACION.md        # Guía de implementación
├── MIGRACIONES.md          # Entity Framework
├── TESTS.md                # Ejemplos de pruebas
├── DESPLIEGUE_IIS.md       # Producción en Windows Server
├── REQUISITOS.md           # Requerimientos del sistema
├── SEGURIDAD.md            # Análisis de seguridad
├── CHANGELOG.md            # Versiones y cambios
└── DOCUMENTACION_INDEX.md  # Este archivo
```

### Herramientas

```
GitHubTest2026/
├── GitHubTest2026-Setup.ps1 # Script de setup
└── .gitignore              # Archivos ignorados en Git
```

---

## Información de Contacto

### Para Problemas Técnicos

- **Referencia de Código**: Ver `README.md` sección "Estructura del Proyecto"
- **Errores de BD**: Ver `MIGRACIONES.md` sección "Troubleshooting"
- **Despliegue**: Ver `DESPLIEGUE_IIS.md` sección "Troubleshooting"
- **Seguridad**: Ver `SEGURIDAD.md` sección "Vulnerabilidades Mitigadas"

### Para Preguntas Frecuentes

1. **¿Cómo cambio el puerto?** → `launchSettings.json`
2. **¿Cómo cambio la BD?** → `appsettings.json` ConnectionString
3. **¿Cómo expiro el JWT?** → `appsettings.json` ExpirationMinutes
4. **¿Cómo agrego un endpoint?** → `Program.cs` + guía en README.md

---

## Recursos Externos

### .NET y C#
- [Documentación oficial .NET 10](https://learn.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)

### Seguridad
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [NIST Cybersecurity](https://www.nist.gov/cyberframework/)
- [JWT.io](https://jwt.io/)

### Windows Server
- [IIS Documentation](https://learn.microsoft.com/en-us/iis/)
- [SQL Server Documentation](https://learn.microsoft.com/en-us/sql/sql-server/)

---

## Checklist de Lectura

Marca conforme vayas leyendo:

- [ ] QUICKSTART.md - Inicio rápido
- [ ] README.md - Features y endpoints
- [ ] IMPLEMENTACION.md - Fases de deployment
- [ ] MIGRACIONES.md - Gestión de BD
- [ ] TESTS.md - Ejemplos prácticos
- [ ] DESPLIEGUE_IIS.md - Producción
- [ ] SEGURIDAD.md - Análisis de vulnerabilidades
- [ ] REQUISITOS.md - Sistema mínimo

---

## Versión del Proyecto

- **Versión Actual**: 1.0.0
- **Fecha**: 18 de Enero de 2026
- **Framework**: .NET 10
- **Base de Datos**: SQL Server
- **Hosting**: IIS (Windows Server 2022)

---

## Notas Importantes

🔒 **Seguridad**: 
- Cambiar clave JWT antes de producción
- Usar HTTPS obligatorio
- Habilitar backups automáticos

📊 **Monitoreo**:
- Configurar alertas de errores
- Monitorear performance
- Revisar logs regularmente

📈 **Escalabilidad**:
- Pool de conexiones a BD
- Caché distribuido (Redis)
- Load balancing

---

**¡Listo para empezar! 🚀**

Recomendación: Empieza por [QUICKSTART.md](./QUICKSTART.md)

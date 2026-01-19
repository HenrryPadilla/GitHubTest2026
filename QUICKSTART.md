# Inicio Rápido - GitHubTest2026 API

## 5 Minutos para Empezar

### Paso 1: Restaurar y Compilar

```powershell
dotnet restore
dotnet build
```

### Paso 2: Crear Migraciones

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Paso 3: Ejecutar la API

```powershell
dotnet run
```

La API estará disponible en: `http://localhost:5000`

---

## 10 Minutos para Probar

### 1. Acceder a Swagger

Abrir navegador: http://localhost:5000/swagger/index.html

### 2. Crear Cliente

```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "admin",
    "contraseña": "Admin123!@",
    "nombre": "Administrador",
    "email": "admin@example.com"
  }'
```

**Respuesta** (guardar `clienteId`):
```json
{
  "clienteId": 1,
  "usuario": "admin",
  "nombre": "Administrador",
  "email": "admin@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": null,
  "descripcion": null
}
```

### 3. Login y Obtener JWT

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "admin",
    "contraseña": "Admin123!@"
  }'
```

**Respuesta** (guardar `token`):
```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "mensaje": "Autenticación exitosa",
  "expiracionToken": "2026-01-18T20:30:00Z"
}
```

### 4. Probar Endpoint Protegido

```bash
curl -X GET http://localhost:5000/api/status \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta**:
```json
{
  "estado": "OK",
  "mensaje": "La API GitHubTest2026 está funcionando correctamente",
  "timestamp": "2026-01-18T19:30:00Z",
  "versión": "1.0.0"
}
```

---

## Errores Comunes y Soluciones

### Error: "The specified module could not be found"

**Causa**: Falta .NET Runtime
**Solución**: `dotnet --version` y descargar si no está instalado

### Error: "Could not connect to database"

**Causa**: SQL Server no accessible
**Solución**: 
```powershell
sqlcmd -S DES-APLICABE01 -U app_githubprueba -P app_githubprueba
```

### Error: "The password does not match requirements"

**Causa**: Contraseña débil
**Solución**: Usar formato: `Palabra123!@` (mayúscula, minúscula, número, especial)

### Error 401 en endpoint protegido

**Causa**: JWT ausente o inválido
**Solución**: Incluir header: `Authorization: Bearer {token}`

---

## Comandos Útiles

```powershell
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar
dotnet run

# Ejecutar en configuración Release
dotnet run -c Release

# Crear migración
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update

# Ver estado de migraciones
dotnet ef migrations list

# Limpiar base de datos (reset)
dotnet ef database update 0

# Publicar para producción
dotnet publish -c Release -o ./publish

# Ejecutar tests (cuando existan)
dotnet test
```

---

## Estructura de Carpetas

```
.
├── Models/                    # Entidades
│   └── Cliente.cs
├── Data/                     # Acceso a BD
│   └── ApplicationDbContext.cs
├── Services/                 # Servicios
│   ├── SecurityService.cs
│   ├── JwtService.cs
│   └── ClienteService.cs
├── DTOs/                     # Transfer Objects
│   └── Dto.cs
├── Migrations/               # EF Core Migrations
├── Properties/
│   └── launchSettings.json
├── Program.cs                # Aplicación principal
├── GitHubTest2026.csproj     # Proyecto
├── appsettings.json          # Configuración
├── appsettings.Development.json
└── README.md
```

---

## Variables de Entorno (Opcional)

```powershell
# Usar variables de entorno en vez de appsettings.json
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ConnectionStrings__DefaultConnection = "Server=..."
$env:Jwt__SecretKey = "..."

dotnet run
```

---

## Debugging en VS Code

1. Instalar extensión: **C# Dev Kit**
2. Presionar `F5` para iniciar debugger
3. Colocar breakpoints
4. Ejecutar requests contra http://localhost:5000

---

## Próximos Pasos

1. **Leer documentación**: 
   - `README.md` - Descripción general
   - `SEGURIDAD.md` - Mitigaciones de vulnerabilidades

2. **Entender la arquitectura**:
   - Ver `Program.cs` - Configuración
   - Ver `Services/` - Lógica de negocio

3. **Ejecutar tests**:
   - `TESTS.md` - Ejemplos de curl/Postman
   - Usar Swagger UI para probar interactivamente

4. **Preparar despliegue**:
   - `DESPLIEGUE_IIS.md` - Guía para Windows Server

5. **Revisar seguridad**:
   - `SEGURIDAD.md` - Análisis de vulnerabilidades
   - Cambiar clave JWT antes de producción

---

## Recursos Útiles

- [Documentación .NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [JWT Auth en .NET](https://learn.microsoft.com/en-us/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytoken)
- [Swagger/OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/tutorials/web-api-help-pages-using-swagger)
- [OWASP Security](https://owasp.org/www-project-web-security-testing-guide/)

---

## Soporte

Para problemas:
1. Ver `REQUISITOS.md` - Verificar sistema
2. Ver `README.md` - Sección Troubleshooting
3. Ver logs: `Console output` en VS Code
4. Ejecutar: `dotnet doctor` (si está disponible)

---

¡Listo! Ya tienes la API ejecutando. 🚀

Próximo: Acceder a http://localhost:5000/swagger/index.html

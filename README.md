# GitHubTest2026 API

## Descripción

API Minimal de .NET 10 para gestión de clientes con autenticación JWT, implementada con Entity Framework Core y SQL Server. La API proporciona operaciones CRUD completas para clientes, autenticación segura con JWT, y un endpoint de estado.

## Características

### 1. **CRUD de Clientes**
- ✅ Crear nuevo cliente
- ✅ Obtener todos los clientes
- ✅ Obtener cliente por ID
- ✅ Actualizar cliente
- ✅ Eliminar cliente
- ✅ Cambiar contraseña

### 2. **Autenticación JWT**
- ✅ Generación de JWT sin requerir token previo
- ✅ Validación de credenciales
- ✅ Token con expiración configurable
- ✅ Claims personalizados

### 3. **Endpoint de Estado**
- ✅ Validación de estado de API (requiere JWT)
- ✅ Información de versión
- ✅ Timestamp de respuesta

## Seguridad Implementada

### Hashing de Contraseñas
- **Algoritmo**: PBKDF2 con SHA256
- **Salt**: 16 bytes (128 bits)
- **Iteraciones**: 10,000
- **Hash Size**: 20 bytes (160 bits)

### Autenticación JWT
- **Algoritmo de Firma**: HMAC SHA256
- **Clave Secreta**: Mínimo 32 caracteres
- **Validación**: Issuer, Audience, Lifetime
- **Claims**: ClienteId, Usuario, Email, Scope

### Validación de Contraseñas
- **Longitud Mínima**: 8 caracteres
- **Máxima**: 128 caracteres
- **Requisitos**:
  - Al menos una letra mayúscula
  - Al menos una letra minúscula
  - Al menos un número
  - Al menos un carácter especial (@$!%*?&)

### Protecciones Adicionales
- Validación de entrada en todos los endpoints
- Índices únicos en Usuario y Email
- Estados de cliente controlados
- Soft delete mediante estado
- CORS configurado
- HTTPS requerido en producción

## Requisitos Previos

- **.NET 10 SDK** o superior
- **SQL Server 2019** o superior
- **Windows Server 2022** (para despliegue en IIS)

## Configuración

### 1. Base de Datos

La base de datos `DB_GitHubTest26` ya debe existir en `DES-APLICABE01` con el usuario `app_githubprueba`.

**Cadena de Conexión**:
```
Server=DES-APLICABE01;Database=DB_GitHubTest26;User Id=app_githubprueba;Password=app_githubprueba;
```

### 2. Archivo appsettings.json

Configurar los siguientes valores:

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
  }
}
```

⚠️ **Importante**: En producción, cambiar la clave secreta JWT y usar valores seguros.

## Instalación y Ejecución

### Desarrollo Local

```powershell
# 1. Restaurar paquetes NuGet
dotnet restore

# 2. Crear migraciones
dotnet ef migrations add InitialCreate

# 3. Actualizar base de datos
dotnet ef database update

# 4. Ejecutar la aplicación
dotnet run
```

### Publicación en IIS (Windows Server 2022)

```powershell
# 1. Publicar en Release
dotnet publish -c Release -o ./publish

# 2. Copiar archivos al servidor IIS
# Copiar contenido de ./publish a: C:\inetpub\wwwroot\GitHubTest2026

# 3. Configurar Application Pool en IIS
# - Nombre: GitHubTest2026AppPool
# - Versión de .NET: Sin código administrado (Unmanaged)
# - Modo de canalización: Integrado

# 4. Crear sitio web en IIS
# - Nombre: GitHubTest2026
# - Ruta física: C:\inetpub\wwwroot\GitHubTest2026
# - Pool de aplicaciones: GitHubTest2026AppPool
# - Enlace: https://[tu-dominio]:443

# 5. Instalar ASP.NET Core Hosting Bundle en Windows Server 2022
# Descargar desde: https://dotnet.microsoft.com/en-us/download/dotnet
```

## Endpoints de la API

### 1. Autenticación (Sin JWT requerido)

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "usuario": "usuario_ejemplo",
  "contraseña": "Contraseña123!@"
}
```

**Respuesta Exitosa (200)**:
```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "mensaje": "Autenticación exitosa",
  "expiracionToken": "2026-01-18T20:30:00Z"
}
```

**Respuesta Fallida (401)**:
```json
{}
```

---

### 2. CRUD de Clientes

#### Crear Cliente (Sin JWT requerido)
```http
POST /api/clientes
Content-Type: application/json

{
  "usuario": "nuevo_cliente",
  "contraseña": "Contraseña123!@",
  "nombre": "Juan Pérez",
  "email": "juan@example.com",
  "descripcion": "Cliente ejemplo"
}
```

**Respuesta (201)**:
```json
{
  "clienteId": 1,
  "usuario": "nuevo_cliente",
  "nombre": "Juan Pérez",
  "email": "juan@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": null,
  "descripcion": "Cliente ejemplo"
}
```

---

#### Obtener Todos los Clientes (Requiere JWT)
```http
GET /api/clientes
Authorization: Bearer {jwt_token}
```

**Respuesta (200)**:
```json
[
  {
    "clienteId": 1,
    "usuario": "cliente1",
    "nombre": "Cliente Uno",
    "email": "cliente1@example.com",
    "estado": "Activo",
    "fechaCreacion": "2026-01-18T19:30:00Z",
    "fechaModificacion": null,
    "descripcion": null
  }
]
```

---

#### Obtener Cliente por ID (Requiere JWT)
```http
GET /api/clientes/1
Authorization: Bearer {jwt_token}
```

**Respuesta (200)**:
```json
{
  "clienteId": 1,
  "usuario": "cliente1",
  "nombre": "Cliente Uno",
  "email": "cliente1@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": null,
  "descripcion": null
}
```

---

#### Actualizar Cliente (Requiere JWT)
```http
PUT /api/clientes/1
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
  "nombre": "Cliente Uno Actualizado",
  "email": "cliente_nuevo@example.com",
  "estado": "Activo",
  "descripcion": "Descripción actualizada"
}
```

**Respuesta (200)**:
```json
{
  "clienteId": 1,
  "usuario": "cliente1",
  "nombre": "Cliente Uno Actualizado",
  "email": "cliente_nuevo@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": "2026-01-18T20:00:00Z",
  "descripcion": "Descripción actualizada"
}
```

---

#### Eliminar Cliente (Requiere JWT)
```http
DELETE /api/clientes/1
Authorization: Bearer {jwt_token}
```

**Respuesta (204)**: Sin contenido

---

#### Cambiar Contraseña (Requiere JWT)
```http
POST /api/clientes/1/change-password
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
  "contraseñaActual": "Contraseña123!@",
  "contraseñaNueva": "NuevaContraseña456!@"
}
```

**Respuesta (200)**:
```json
{
  "mensaje": "Contraseña actualizada exitosamente"
}
```

---

### 3. Estado de la API

#### Obtener Estado (Requiere JWT)
```http
GET /api/status
Authorization: Bearer {jwt_token}
```

**Respuesta (200)**:
```json
{
  "estado": "OK",
  "mensaje": "La API GitHubTest2026 está funcionando correctamente",
  "timestamp": "2026-01-18T19:30:00Z",
  "versión": "1.0.0"
}
```

---

## Swagger UI

Acceder a la documentación interactiva:
- **URL**: `http://localhost:5000/swagger/index.html`
- **Descripción**: Interfaz Swagger que permite probar todos los endpoints

## Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 | OK - Solicitud exitosa |
| 201 | Created - Recurso creado exitosamente |
| 204 | No Content - Solicitud exitosa sin contenido |
| 400 | Bad Request - Solicitud inválida |
| 401 | Unauthorized - No autenticado o JWT inválido |
| 404 | Not Found - Recurso no encontrado |
| 500 | Internal Server Error - Error del servidor |

## Estructura del Proyecto

```
GitHubTest2026/
├── Models/
│   └── Cliente.cs                 # Modelo de datos
├── Data/
│   └── ApplicationDbContext.cs    # Contexto de EF Core
├── Services/
│   ├── SecurityService.cs         # Servicio de hash de contraseñas
│   ├── JwtService.cs              # Servicio de JWT
│   └── ClienteService.cs          # Servicio de lógica de negocio
├── DTOs/
│   └── Dto.cs                     # Data Transfer Objects
├── Program.cs                     # Configuración principal
├── appsettings.json               # Configuración
├── GitHubTest2026.csproj          # Archivo del proyecto
└── README.md                      # Este archivo
```

## Mejores Prácticas Implementadas

### ✅ Seguridad
- Hashing PBKDF2 con salt único para cada contraseña
- JWT con validación completa
- CORS configurado
- Validación de entrada en todos los endpoints
- Índices únicos en campos sensibles

### ✅ Código Limpio
- Interfaz-Servicio pattern
- Inyección de dependencias
- DTOs para separar modelos
- Comentarios XML para documentación
- Nombres descriptivos

### ✅ Mantenibilidad
- Entity Framework Core para ORM
- Migrations para control de versiones de BD
- Configuración centralizada
- Tratamiento de excepciones

### ✅ Rendimiento
- Async/Await en todas las operaciones
- Índices de base de datos
- Queries optimizadas

## Logs y Debugging

El archivo `appsettings.json` controla los niveles de log:

```json
"Logging": {
  "LogLevel": {
    "Default": "Information",
    "Microsoft.AspNetCore": "Warning"
  }
}
```

Para desarrollo, usar `appsettings.Development.json` con nivel `Debug`.

## Troubleshooting

### Error: "La clave secreta JWT no está configurada"
**Solución**: Verificar que `appsettings.json` contiene la sección `Jwt` con `SecretKey`.

### Error: "No se puede conectar a la base de datos"
**Solución**: 
- Verificar que SQL Server está corriendo en `DES-APLICABE01`
- Verificar credenciales en la cadena de conexión
- Verificar que la base de datos `DB_GitHubTest26` existe
- Verificar permisos del usuario `app_githubprueba`

### Error: "La contraseña no cumple requisitos"
**Solución**: La contraseña debe contener:
- Mínimo 8 caracteres
- Al menos una mayúscula
- Al menos una minúscula
- Al menos un número
- Al menos un carácter especial (@$!%*?&)

## Despliegue en IIS

### Requisitos en Windows Server 2022

1. **.NET 10 Hosting Bundle**
   ```powershell
   # Descargar e instalar desde:
   # https://dotnet.microsoft.com/en-us/download/dotnet/10.0
   ```

2. **IIS Habilitado**
   ```powershell
   # En PowerShell como administrador:
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-ApplicationDevelopment
   ```

3. **Certificado SSL/TLS** (Recomendado)
   - Usar Let's Encrypt o certificado corporativo

### Pasos de Despliegue

1. **Publicar aplicación**:
   ```powershell
   dotnet publish -c Release -o C:\PublishOutput
   ```

2. **Copiar archivos**:
   ```powershell
   xcopy C:\PublishOutput C:\inetpub\wwwroot\GitHubTest2026 /E /I
   ```

3. **Configurar en IIS**:
   - Application Pool: Sin código administrado
   - Framework: Ninguno
   - Modo canalización: Integrado

4. **Reiniciar IIS**:
   ```powershell
   iisreset /restart
   ```

5. **Acceder a la API**:
   - Swagger: `https://[servidor]:443/swagger/index.html`
   - API: `https://[servidor]:443/api`

## Licencia

Este proyecto está bajo licencia MIT.

## Autor

GitHub Copilot - Enero 2026

## Soporte

Para reportar problemas o sugerencias, contactar al equipo de desarrollo.

---

**Última actualización**: 18 de Enero de 2026

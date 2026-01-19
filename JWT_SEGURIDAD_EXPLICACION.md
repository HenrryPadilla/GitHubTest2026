# Verificación de la Configuración JWT en Swagger

## Resumen de lo que se configuró

### 1. Esquema de Seguridad JWT
En el archivo `Program.cs`, se agregó:

```csharp
options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT",
    Description = "Ingresa tu token JWT. Ejemplo: Bearer eyJhbGciOiJIUzI1NiIs..."
});
```

Esto crea un esquema de autenticación llamado "Bearer" que:
- ✅ Acepta tokens en formato JWT
- ✅ Usa el esquema HTTP Bearer (estándar OAuth 2.0)
- ✅ Muestra instrucciones en Swagger

### 2. Requisitos de Seguridad Globales
Se configuró que todos los endpoints requieren el token:

```csharp
options.AddSecurityRequirement(new OpenApiSecurityRequirement
{
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        new string[] { }
    }
});
```

Esto significa que el esquema "Bearer" aparecerá en todos los endpoints protegidos.

### 3. Endpoints Protegidos
Los endpoints que requieren JWT tienen:

```csharp
.RequireAuthorization()
```

Por ejemplo:
```csharp
app.MapGet("/api/clientes", async (IClienteService clienteService) =>
{
    // ... lógica
})
.RequireAuthorization()  // ← Requiere JWT
```

---

## Cómo se verá en Swagger

### Botón "Authorize"
En la esquina superior derecha de Swagger, verás un botón **"Authorize"**

### Al hacer clic en "Authorize"
Se abrirá un diálogo que dice:

```
Available authorizations

Bearer (apiKey) - HTTP bearer
Ingresa tu token JWT. Ejemplo: Bearer eyJhbGciOiJIUzI1NiIs...

[Input field]
[Authorize] [Cancel]
```

### Ingresar el Token
Debes copiar el token JWT que recibiste de `/api/auth/login` y pegarlo así:

```
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJjbGllbnRlMSIsImp0aSI6ImM4YzhhZjI2LWY4ZTItNGQyNC05MzQ0LTI2OTU1ZTdhODcyNyIsImlhdCI6MTcwODc0NjAwMCwiZXhwIjoxNzA4NzQ5NjAwfQ.abcdefghijklmnopqrstuvwxyz123456789
```

---

## Estructura del JWT

Un token JWT tiene 3 partes separadas por puntos (`.`):

### Header
```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```
- Algoritmo: HMAC SHA256
- Tipo: JWT

### Payload (Claims)
```json
{
  "sub": "cliente1",
  "jti": "c8c8af26-f8e2-4d24-9344-26955e7a8727",
  "iat": 1708746000,
  "exp": 1708749600,
  "iss": "GitHubTest2026",
  "aud": "GitHubTest2026API",
  "scope": "api",
  "email": "cliente@example.com"
}
```
- `sub`: Usuario (subject)
- `jti`: ID único del token
- `iat`: Tiempo de generación
- `exp`: Tiempo de expiración (60 minutos después de `iat`)
- `iss`: Emisor
- `aud`: Audiencia
- `scope`: Alcance
- `email`: Email del cliente

### Signature (Firma)
```
HMACSHA256(
  base64UrlEncode(header) + "." +
  base64UrlEncode(payload),
  clave_secreta
)
```

La firma garantiza que el token no ha sido modificado y fue generado por la API.

---

## Flujo de Seguridad

```
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENTE/NAVEGADOR                         │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ 1. POST /api/clientes (crear)
                         ↓
┌─────────────────────────────────────────────────────────────────┐
│                          API .NET 10                            │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ POST /api/clientes (Sin autenticación requerida)        │   │
│  │ ↓ Valida contraseña con PBKDF2 SHA256                   │   │
│  │ ↓ Crea cliente en BD                                    │   │
│  └─────────────────────────────────────────────────────────┘   │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ 2. POST /api/auth/login
                         ↓
┌─────────────────────────────────────────────────────────────────┐
│                          API .NET 10                            │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ POST /api/auth/login (Sin autenticación requerida)      │   │
│  │ ↓ Valida credenciales contra BD                         │   │
│  │ ↓ Genera JWT con HS256                                  │   │
│  │ ↓ Retorna token (válido 60 minutos)                     │   │
│  └─────────────────────────────────────────────────────────┘   │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ 3. Token JWT recibido
                         ↓
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENTE/NAVEGADOR                         │
│ Ingresa en Swagger: Authorization: Bearer <token>               │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ 4. GET /api/clientes
                         │    Header: Authorization: Bearer <token>
                         ↓
┌─────────────────────────────────────────────────────────────────┐
│                          API .NET 10                            │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ JwtBearer Middleware: Valida token                       │   │
│  │ ✓ Verifica firma (firma digital)                        │   │
│  │ ✓ Valida no ha expirado                                 │   │
│  │ ✓ Valida emisor (Issuer)                                │   │
│  │ ✓ Valida audiencia (Audience)                           │   │
│  │ ✓ Token válido → Siguiente middleware                   │   │
│  │                                                          │   │
│  │ GET /api/clientes (Autorizado)                          │   │
│  │ ↓ Retorna lista de clientes                             │   │
│  └─────────────────────────────────────────────────────────┘   │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ 5. Respuesta: Lista de clientes
                         ↓
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENTE/NAVEGADOR                         │
│ Ver datos en Swagger                                            │
└─────────────────────────────────────────────────────────────────┘
```

---

## Validaciones Realizadas

### En el Middleware JWT
```
✓ Firma válida (no manipulado)
✓ Vigencia: exp > ahora
✓ Emisor correcto: iss == "GitHubTest2026"
✓ Audiencia correcta: aud == "GitHubTest2026API"
✓ Tiempo de generación válido: iat <= ahora
✓ Sin desviación de reloj: 0 segundos de tolerancia (ClockSkew = TimeSpan.Zero)
```

### En los Endpoints Protegidos
```
✓ Usuario autenticado (RequireAuthorization)
✓ Token presente
✓ Token válido
→ Acceso permitido
```

---

## Seguridad Implementada

| Aspecto | Implementación |
|--------|-----------------|
| **Contraseñas** | PBKDF2 SHA256, 10,000 iteraciones, salt único |
| **Tokens** | JWT con HS256 (HMAC SHA256) |
| **Validación JWT** | Firma, emisor, audiencia, expiración |
| **CORS** | Configurado para localhost:3000, 4200, 5000 |
| **HTTPS** | Redirección configurada (deshabilitada en desarrollo) |
| **Expiración** | 60 minutos |
| **Claim Skew** | 0 segundos (sin tolerancia) |

---

## Endpoint de Prueba Rápida

Para verificar que todo está funcionando:

1. **GET http://localhost:5000/** - Sin autenticación
   - Retorna información de la API

2. **POST http://localhost:5000/api/clientes** - Sin autenticación
   - Crea un cliente

3. **POST http://localhost:5000/api/auth/login** - Sin autenticación
   - Retorna un JWT token

4. **GET http://localhost:5000/api/clientes** - Con autenticación
   - Requiere header: `Authorization: Bearer <token>`
   - Retorna lista de clientes

---

## ¡Listo para Usar! 🚀

La configuración de JWT en Swagger está completa. Ahora puedes:
- ✅ Crear clientes sin autenticación
- ✅ Obtener tokens sin autenticación
- ✅ Autorizar en Swagger con el botón "Authorize"
- ✅ Usar todos los endpoints protegidos con una sola autorización

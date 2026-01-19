# 🔑 Guía Visual - Usar JWT en Swagger

## Vista General

```
┌─────────────────────────────────────────────────────────────────────┐
│                      SWAGGER UI                                     │
│  http://localhost:5000/swagger                                      │
│                                                                     │
│  ┌──────────────────────────────────┐  ┌──────────────────────┐   │
│  │                                  │  │  [Authorize] Botón   │   │
│  │     ENDPOINTS                    │  │  (Esquina superior)  │   │
│  │                                  │  └──────────────────────┘   │
│  │  POST /api/clientes              │                             │
│  │  POST /api/auth/login            │                             │
│  │  GET  /api/clientes              │                             │
│  │  GET  /api/clientes/{id}         │                             │
│  │  PUT  /api/clientes/{id}         │                             │
│  │  DELETE /api/clientes/{id}       │                             │
│  │  POST /api/clientes/{id}/...     │                             │
│  │  GET  /api/status                │                             │
│  │                                  │                             │
│  └──────────────────────────────────┘                             │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Paso 1: Crear un Cliente (Sin Token)

### En Swagger

```
┌─────────────────────────────────────────────────────┐
│ POST /api/clientes                                  │
│                                                     │
│ [▼] POST /api/clientes                              │
│     Crea un nuevo cliente                           │
│                                                     │
│     [Try it out]  [Execute]                         │
└─────────────────────────────────────────────────────┘
```

### Haz clic en "Try it out"

```
┌─────────────────────────────────────────────────────┐
│ POST /api/clientes                                  │
│                                                     │
│ Request body ✱                                      │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ {                                               │ │
│ │   "usuario": "mi_usuario",                      │ │
│ │   "contraseña": "Pass@1234",                    │ │
│ │   "nombre": "Mi Nombre",                        │ │
│ │   "email": "mi@email.com",                      │ │
│ │   "descripcion": "Mi descripcion"               │ │
│ │ }                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ [Execute]                                           │
└─────────────────────────────────────────────────────┘
```

### Haz clic en "Execute"

```
┌─────────────────────────────────────────────────────┐
│ Response                                            │
│                                                     │
│ Code: 201                                           │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ {                                               │ │
│ │   "clienteId": 1,                               │ │
│ │   "usuario": "mi_usuario",                      │ │
│ │   "nombre": "Mi Nombre",                        │ │
│ │   "email": "mi@email.com",                      │ │
│ │   "descripcion": "Mi descripcion",              │ │
│ │   "estado": "Activo",                           │ │
│ │   "fechaCreacion": "2026-01-18T..."             │ │
│ │ }                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ✓ Cliente creado exitosamente                       │
└─────────────────────────────────────────────────────┘
```

---

## Paso 2: Obtener Token JWT (Sin Token)

### En Swagger

```
┌─────────────────────────────────────────────────────┐
│ POST /api/auth/login                                │
│                                                     │
│ [▼] POST /api/auth/login                            │
│     Autentica un cliente y retorna JWT              │
│                                                     │
│     [Try it out]  [Execute]                         │
└─────────────────────────────────────────────────────┘
```

### Ingresa credenciales

```
┌─────────────────────────────────────────────────────┐
│ POST /api/auth/login                                │
│                                                     │
│ Request body ✱                                      │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ {                                               │ │
│ │   "usuario": "mi_usuario",                      │ │
│ │   "contraseña": "Pass@1234"                     │ │
│ │ }                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ [Execute]                                           │
└─────────────────────────────────────────────────────┘
```

### Respuesta con Token

```
┌─────────────────────────────────────────────────────┐
│ Response                                            │
│                                                     │
│ Code: 200                                           │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ {                                               │ │
│ │   "exito": true,                                │ │
│ │   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpX │ │
│ │             VCJ9.eyJzdWIiOiJtaV91c3VhcmlvIiwi │ │
│ │             anRpIjoiMTIzNDU2Nzg5MCIsImlhdCI6MT │ │
│ │             cwMDAwLCJleHAiOjE3MDMwMDMwMDB9.xYz │ │
│ │             ...",                               │ │
│ │   "mensaje": "Login exitoso"                    │ │
│ │ }                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ✓ COPIA el valor del token                          │
└─────────────────────────────────────────────────────┘
```

### Copia el Token

```
🔄 Selecciona todo el valor del "token"
   (desde eyJ... hasta ...xyz)

Ej: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJtaV91c3VhcmlvIiwi...

📋 Cópialo al portapapeles
   Ctrl+C
```

---

## Paso 3: Autorizar en Swagger

### Haz clic en el botón "Authorize"

```
┌─────────────────────────────────────────────────────┐
│                  SWAGGER UI                         │
│                                                     │
│  ┌─────────┐                                        │
│  │ SWAGGER │                                        │
│  └─────────┘                                        │
│                                              ┌─────┐│
│                                              │Auth ││
│                                              │orize││
│                                              │     ││
│                                              └─────┘│
│                                           (Haz clic)│
└─────────────────────────────────────────────────────┘
```

### Diálogo de Autorización

```
┌─────────────────────────────────────────────────────┐
│  Available authorizations                           │
│                                                     │
│  🔒 Bearer (apiKey) - HTTP bearer                   │
│  Ingresa tu token JWT...                            │
│                                                     │
│  ┌─────────────────────────────────────────────────┐│
│  │ Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9... ││
│  │        ▲ Escribe el token aquí                   ││
│  │        (o pega con Ctrl+V)                       ││
│  └─────────────────────────────────────────────────┘│
│                                                     │
│  [Authorize]  [Cancel]                              │
└─────────────────────────────────────────────────────┘
```

### Ingresa el Token

```
Formato correcto:

┌──────────────────────────────────────────────────────┐
│ Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzd... │
│ ▲      ▲                                              │
│ |      └─ Espacio + Token JWT                        │
│ └─ Palabra "Bearer" (necesaria)                      │
└──────────────────────────────────────────────────────┘

Ejemplo completo:
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWI...
```

### Haz clic en "Authorize"

```
┌─────────────────────────────────────────────────────┐
│  Available authorizations                           │
│                                                     │
│  Bearer (apiKey) - HTTP bearer                      │
│                                                     │
│  ┌─────────────────────────────────────────────────┐│
│  │ Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9... ││
│  └─────────────────────────────────────────────────┘│
│                                                     │
│  [Authorize]  [Cancel]  ← Haz clic en Authorize   │
│         ▲                                            │
│         └─ Botón de autorización                    │
└─────────────────────────────────────────────────────┘
```

### Confirmar Autorización

```
┌─────────────────────────────────────────────────────┐
│  Authorize successfully                             │
│                                                     │
│  ✓ You are authorized now                           │
│                                                     │
│  ┌─────────────────────────────────────────────────┐│
│  │ Bearer: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..  ││
│  └─────────────────────────────────────────────────┘│
│                                                     │
│  [Close]                                            │
└─────────────────────────────────────────────────────┘
```

### Haz clic en "Close"

```
Listo para usar endpoints protegidos ✓
```

---

## Paso 4: Usar Endpoints Protegidos

### GET /api/clientes (Protegido)

```
┌─────────────────────────────────────────────────────┐
│ GET /api/clientes                                   │
│                                                     │
│ [▼] GET /api/clientes                               │
│     Obtiene todos los clientes                      │
│                                                     │
│     🔒 Requiere autenticación                       │
│                                                     │
│     [Try it out]  [Execute]                         │
└─────────────────────────────────────────────────────┘
```

### Haz clic en "Try it out" y "Execute"

```
┌─────────────────────────────────────────────────────┐
│ GET /api/clientes                                   │
│                                                     │
│ [Try it out]  [Execute]  ← Haz clic                 │
│                                                     │
│ Requests URL                                        │
│ http://localhost:5000/api/clientes                  │
│                                                     │
│ Headers (automático)                                │
│ Authorization: Bearer eyJhbGciOiJIUzI1NiIs...       │
│                ▲ Se envía automáticamente            │
└─────────────────────────────────────────────────────┘
```

### Respuesta Exitosa

```
┌─────────────────────────────────────────────────────┐
│ Response                                            │
│                                                     │
│ Code: 200                                           │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ [                                               │ │
│ │   {                                             │ │
│ │     "clienteId": 1,                             │ │
│ │     "usuario": "mi_usuario",                    │ │
│ │     "nombre": "Mi Nombre",                      │ │
│ │     "email": "mi@email.com",                    │ │
│ │     "estado": "Activo",                         │ │
│ │     "fechaCreacion": "2026-01-18..."            │ │
│ │   }                                             │ │
│ │ ]                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ✓ ¡Funciona! Token fue validado                     │
└─────────────────────────────────────────────────────┘
```

---

## ¿Qué Sucede Internamente?

```
┌──────────────────┐
│ Swagger UI       │
│ (Navegador)      │
└────────┬─────────┘
         │
         │ 1. Click en [Execute]
         │
         ↓
┌──────────────────────────────────────────┐
│ Header agregado automáticamente:         │
│ Authorization: Bearer eyJhbGciOiJIUzI1... │
└────────┬─────────────────────────────────┘
         │
         │ 2. Envía GET /api/clientes
         │
         ↓
┌──────────────────────────────────────────┐
│ Servidor .NET 10                         │
│                                          │
│ JwtBearer Middleware:                    │
│ ✓ Extrae token del header                │
│ ✓ Verifica firma (HMAC SHA256)           │
│ ✓ Valida expiración                      │
│ ✓ Valida emisor y audiencia              │
│ ✓ Token válido → Continúa                │
│                                          │
│ GET /api/clientes:                       │
│ ✓ Retorna lista de clientes              │
└────────┬─────────────────────────────────┘
         │
         │ 3. Respuesta JSON
         │
         ↓
┌──────────────────┐
│ Swagger UI       │
│ Muestra datos    │
│ ✓ 200 OK        │
│ ✓ Lista completa │
└──────────────────┘
```

---

## Error: Token Expirado

### Si el Token Expira (60 minutos)

```
┌─────────────────────────────────────────────────────┐
│ Response                                            │
│                                                     │
│ Code: 401 Unauthorized                              │
│                                                     │
│ ┌─────────────────────────────────────────────────┐ │
│ │ {                                               │ │
│ │   "error": "El token ha expirado"              │ │
│ │ }                                               │ │
│ └─────────────────────────────────────────────────┘ │
│                                                     │
│ ✗ Token inválido/expirado                           │
└─────────────────────────────────────────────────────┘
```

### Solución: Obtén un Nuevo Token

1. Vuelve a POST `/api/auth/login`
2. Ingresa credenciales
3. Copia el nuevo token
4. Haz clic en "Authorize" nuevamente
5. Ingresa el nuevo token
6. Continúa usando la API

---

## Cerrar Sesión (Borrar Token)

```
┌─────────────────────────────────────────────────────┐
│ SWAGGER UI                                          │
│                                      ┌──────────┐   │
│                                      │Authorize │   │
│                                      └──────────┘   │
│                                           ▲         │
│                                    Haz clic nuevamente
│                                                     │
└─────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────┐
│ Available authorizations                            │
│                                                     │
│ Bearer: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...     │
│                                                     │
│ [Logout]  ← Haz clic para borrar token              │
└─────────────────────────────────────────────────────┘
```

---

## Resumen

| Acción | Paso |
|--------|------|
| 1. Crear usuario | POST `/api/clientes` (sin token) |
| 2. Login | POST `/api/auth/login` (sin token) |
| 3. Copiar token | Copia el valor del campo `token` |
| 4. Autorizar | Click "Authorize" + ingresa "Bearer <token>" |
| 5. Usar API | Todos los endpoints protegidos ahora funcionan |
| 6. Cerrar sesión | Click "Authorize" + "Logout" |

---

¡Listo! Ahora sabes cómo usar JWT en Swagger. 🎉

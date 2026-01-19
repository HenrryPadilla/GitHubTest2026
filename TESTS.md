# Tests de la API GitHubTest2026

Este archivo contiene ejemplos de cómo probar todos los endpoints de la API.

## Variables Comunes

```
BASE_URL=http://localhost:5000
JWT_TOKEN=[Tu token aquí después de hacer login]
CLIENTE_ID=1
```

## 1. CREAR CLIENTE (POST)

### Ejemplo 1: Crear cliente exitosamente
```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "juan_perez",
    "contraseña": "Segura123!@",
    "nombre": "Juan Pérez",
    "email": "juan.perez@example.com",
    "descripcion": "Cliente VIP"
  }'
```

**Respuesta esperada (201)**:
```json
{
  "clienteId": 1,
  "usuario": "juan_perez",
  "nombre": "Juan Pérez",
  "email": "juan.perez@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": null,
  "descripcion": "Cliente VIP"
}
```

### Ejemplo 2: Crear cliente con contraseña débil (error)
```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "maria_garcia",
    "contraseña": "123",
    "nombre": "María García",
    "email": "maria@example.com"
  }'
```

**Respuesta esperada (400)**:
```json
{
  "error": "La contraseña debe tener entre 8 y 128 caracteres"
}
```

### Ejemplo 3: Crear cliente con usuario existente (error)
```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "juan_perez",
    "contraseña": "Segura456!@",
    "nombre": "Otro Juan",
    "email": "otro@example.com"
  }'
```

**Respuesta esperada (400)**:
```json
{
  "error": "El usuario 'juan_perez' ya existe"
}
```

---

## 2. AUTENTICACIÓN (LOGIN)

### Obtener JWT (sin necesidad de token previo)
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "juan_perez",
    "contraseña": "Segura123!@"
  }'
```

**Respuesta esperada (200)**:
```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvZSBEb2UiLCJpYXQiOjE1MTYyMzkwMjJ9.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c",
  "mensaje": "Autenticación exitosa",
  "expiracionToken": "2026-01-18T20:30:00Z"
}
```

**Nota**: Guardar el token para usar en los siguientes requests.

### Login fallido - Credenciales incorrectas
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "juan_perez",
    "contraseña": "ContraseñaIncorrecta123!@"
  }'
```

**Respuesta esperada (401)**:
```
{}
```

---

## 3. OBTENER CLIENTES (GET)

### Obtener todos los clientes (requiere JWT)
```bash
curl -X GET http://localhost:5000/api/clientes \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (200)**:
```json
[
  {
    "clienteId": 1,
    "usuario": "juan_perez",
    "nombre": "Juan Pérez",
    "email": "juan.perez@example.com",
    "estado": "Activo",
    "fechaCreacion": "2026-01-18T19:30:00Z",
    "fechaModificacion": null,
    "descripcion": "Cliente VIP"
  },
  {
    "clienteId": 2,
    "usuario": "maria_garcia",
    "nombre": "María García",
    "email": "maria.garcia@example.com",
    "estado": "Activo",
    "fechaCreacion": "2026-01-18T19:35:00Z",
    "fechaModificacion": null,
    "descripcion": null
  }
]
```

### Obtener cliente por ID (requiere JWT)
```bash
curl -X GET http://localhost:5000/api/clientes/1 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (200)**:
```json
{
  "clienteId": 1,
  "usuario": "juan_perez",
  "nombre": "Juan Pérez",
  "email": "juan.perez@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": null,
  "descripcion": "Cliente VIP"
}
```

### Obtener cliente que no existe (requiere JWT)
```bash
curl -X GET http://localhost:5000/api/clientes/999 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (404)**:
```json
{
  "error": "Cliente con ID 999 no encontrado"
}
```

---

## 4. ACTUALIZAR CLIENTE (PUT)

### Actualizar datos de cliente (requiere JWT)
```bash
curl -X PUT http://localhost:5000/api/clientes/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "nombre": "Juan Pérez González",
    "email": "juan.nuevo@example.com",
    "estado": "Activo",
    "descripcion": "Cliente Premium actualizado"
  }'
```

**Respuesta esperada (200)**:
```json
{
  "clienteId": 1,
  "usuario": "juan_perez",
  "nombre": "Juan Pérez González",
  "email": "juan.nuevo@example.com",
  "estado": "Activo",
  "fechaCreacion": "2026-01-18T19:30:00Z",
  "fechaModificacion": "2026-01-18T20:00:00Z",
  "descripcion": "Cliente Premium actualizado"
}
```

### Actualizar con email duplicado (requiere JWT)
```bash
curl -X PUT http://localhost:5000/api/clientes/2 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "nombre": "María García",
    "email": "juan.nuevo@example.com",
    "estado": "Activo"
  }'
```

**Respuesta esperada (400)**:
```json
{
  "error": "El email 'juan.nuevo@example.com' ya está en uso"
}
```

---

## 5. CAMBIAR CONTRASEÑA (POST)

### Cambiar contraseña con contraseña actual correcta (requiere JWT)
```bash
curl -X POST http://localhost:5000/api/clientes/1/change-password \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "contraseñaActual": "Segura123!@",
    "contraseñaNueva": "NuevaSegura456!@"
  }'
```

**Respuesta esperada (200)**:
```json
{
  "mensaje": "Contraseña actualizada exitosamente"
}
```

### Cambiar contraseña con contraseña actual incorrecta (requiere JWT)
```bash
curl -X POST http://localhost:5000/api/clientes/1/change-password \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -d '{
    "contraseñaActual": "ContraseñaIncorrecta!@",
    "contraseñaNueva": "NuevaSegura456!@"
  }'
```

**Respuesta esperada (400)**:
```json
{
  "error": "La contraseña actual es incorrecta"
}
```

---

## 6. ELIMINAR CLIENTE (DELETE)

### Eliminar cliente existente (requiere JWT)
```bash
curl -X DELETE http://localhost:5000/api/clientes/2 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (204)**: Sin contenido

### Eliminar cliente que no existe (requiere JWT)
```bash
curl -X DELETE http://localhost:5000/api/clientes/999 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (404)**:
```json
{
  "error": "El cliente con ID 999 no existe"
}
```

---

## 7. ESTADO DE LA API (GET)

### Verificar estado de API (requiere JWT válido)
```bash
curl -X GET http://localhost:5000/api/status \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Respuesta esperada (200)**:
```json
{
  "estado": "OK",
  "mensaje": "La API GitHubTest2026 está funcionando correctamente",
  "timestamp": "2026-01-18T20:30:00Z",
  "versión": "1.0.0"
}
```

### Verificar estado sin JWT (error)
```bash
curl -X GET http://localhost:5000/api/status
```

**Respuesta esperada (401)**: Unauthorized

### Verificar estado con JWT expirado (error)
```bash
curl -X GET http://localhost:5000/api/status \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9ExpiredToken..."
```

**Respuesta esperada (401)**: Unauthorized

---

## 8. INFORMACIÓN DE LA API (GET)

### Obtener información general (sin JWT requerido)
```bash
curl -X GET http://localhost:5000/
```

**Respuesta esperada (200)**:
```json
{
  "nombre": "GitHubTest2026 API",
  "versión": "1.0.0",
  "descripción": "API Minimal para gestión de clientes con autenticación JWT",
  "documentación": "/swagger/index.html",
  "endpoints": {
    "autenticacion": {
      "post": "/api/auth/login"
    },
    "clientes": {
      "get": "/api/clientes",
      "getById": "/api/clientes/{clienteId}",
      "post": "/api/clientes",
      "put": "/api/clientes/{clienteId}",
      "delete": "/api/clientes/{clienteId}",
      "changePassword": "POST /api/clientes/{clienteId}/change-password"
    },
    "estado": {
      "get": "/api/status"
    }
  }
}
```

---

## Requisitos de Contraseña

La contraseña debe cumplir con:
- ✅ Mínimo 8 caracteres
- ✅ Máximo 128 caracteres
- ✅ Al menos una letra MAYÚSCULA
- ✅ Al menos una letra minúscula
- ✅ Al menos un número (0-9)
- ✅ Al menos un carácter especial (@$!%*?&)

**Ejemplo válido**: `Segura123!@`
**Ejemplo inválido**: `123456` (sin mayúscula, minúscula, y especial)

---

## Importar en Postman

1. Crear nueva Collection
2. Importar los ejemplos anteriores
3. Usar variable global `{{BASE_URL}}`
4. Guardar JWT en variable `{{JWT_TOKEN}}` después del login
5. Usar `Bearer {{JWT_TOKEN}}` en Authorization

---

## Swagger UI

Acceder a: `http://localhost:5000/swagger/index.html`

Permite probar todos los endpoints de manera interactiva.

---

## Notas Importantes

- El token JWT expira en 60 minutos (configurable en appsettings.json)
- Todos los endpoints CRUD requieren autenticación excepto:
  - `POST /api/clientes` (crear cliente)
  - `POST /api/auth/login` (obtener token)
  - `GET /` (información general)
- El campo `Usuario` es único y no puede repetirse
- El campo `Email` es único y no puede repetirse
- El estado de cliente puede ser: `Activo`, `Inactivo`, `Suspendido`

# 🔐 Guía de Uso - Endpoint BP-Login (Autenticación SOAP)

## Descripción General

El endpoint `/api/auth/bp-login` permite autenticar usuarios contra el servicio web SOAP de **BPAutenticacion** de BANPAIS. 

**Importante**: Este endpoint **REQUIERE** un **Bearer JWT válido** en el header `Authorization`.

---

## 📋 Requisitos Previos

### 1. Obtener un JWT válido
Primero, debes autenticarte con el endpoint local `/api/auth/login`:

```bash
curl -X 'POST' \
  'http://localhost:5000/api/auth/login' \
  -H 'Content-Type: application/json' \
  -d '{
    "usuario": "Cliente1",
    "contraseña": "password123"
  }'
```

**Respuesta esperada:**
```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "mensaje": "Autenticación exitosa"
}
```

**Guarda el valor de `token` - lo necesitarás para el siguiente paso.**

---

## 🔑 Usar el Endpoint BP-Login

### Curl Command (Recomendado)

```bash
curl -X 'POST' \
  'http://localhost:5000/api/auth/bp-login' \
  -H 'accept: application/json' \
  -H 'Authorization: Bearer YOUR_JWT_TOKEN_HERE' \
  -H 'Content-Type: application/json' \
  -d '{
    "usuario": "74106",
    "contraseña": "Tecnologia2026.",
    "grupo": "app_balcam"
  }'
```

### Parámetros

| Parámetro | Tipo | Requerido | Descripción |
|-----------|------|-----------|-------------|
| `usuario` | string | Sí | Usuario de BPAutenticacion (ej: 74106) |
| `contraseña` | string | Sí | Contraseña del usuario en BPAutenticacion |
| `grupo` | string | Sí | Grupo del usuario (ej: app_balcam, OPERACIONES, etc.) |

### Headers Requeridos

| Header | Valor | Descripción |
|--------|-------|-------------|
| `Authorization` | `Bearer {JWT}` | Token JWT obtenido de `/api/auth/login` |
| `Content-Type` | `application/json` | Formato del body |

---

## ✅ Respuesta Exitosa (200 OK)

Si la autenticación contra BPAutenticacion es exitosa:

```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "mensaje": "Autenticación exitosa contra BPAutenticacion",
  "nombreUsuario": "Juan Pérez",
  "usuarioAD": "74106",
  "codigoEmpleado": "EMP001"
}
```

### Campos de Respuesta

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `exito` | boolean | Indica si la autenticación fue exitosa |
| `token` | string | Nuevo JWT generado (válido por 60 minutos) |
| `mensaje` | string | Mensaje descriptivo |
| `nombreUsuario` | string | Nombre completo del usuario |
| `usuarioAD` | string | Usuario Active Directory |
| `codigoEmpleado` | string | Código del empleado |

---

## ❌ Errores Comunes

### Error 1: Sin Token JWT
```json
{
  "error": true,
  "mensaje": "Token de autenticación requerido"
}
```
**Solución**: Incluir el header `Authorization: Bearer {JWT}`

### Error 2: JWT Inválido o Expirado
```
HTTP 401 Unauthorized
```
**Solución**: Obtener un nuevo JWT usando `/api/auth/login`

### Error 3: Credenciales Inválidas en BPAutenticacion
```json
{
  "error": true,
  "mensaje": "Autenticación fallida contra BPAutenticacion"
}
```
**Solución**: Verificar que `usuario`, `contraseña` y `grupo` sean correctos

### Error 4: Datos Requeridos Faltantes
```json
{
  "error": "Usuario, contraseña y grupo son requeridos"
}
```
**Solución**: Verificar que el JSON incluya todos los campos requeridos

---

## 🧪 Ejemplo Completo en PowerShell

```powershell
# Paso 1: Obtener JWT local
$loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" `
  -Method POST `
  -Headers @{"Content-Type" = "application/json"} `
  -Body @{usuario = "Cliente1"; contraseña = "password123"} | ConvertTo-Json

$jwt = $loginResponse.token

# Paso 2: Usar el JWT para autenticar contra BPAutenticacion
$bpResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/bp-login" `
  -Method POST `
  -Headers @{
    "Authorization" = "Bearer $jwt"
    "Content-Type" = "application/json"
  } `
  -Body @{
    usuario = "74106"
    contraseña = "Tecnologia2026."
    grupo = "app_balcam"
  } | ConvertTo-Json | ConvertFrom-Json

Write-Host "Nuevo JWT: $($bpResponse.token)"
Write-Host "Usuario: $($bpResponse.nombreUsuario)"
```

---

## 🔄 Flujo de Autenticación

```
┌─────────────────────────────────────────────────────┐
│ 1. Usuario obtiene JWT local (/api/auth/login)     │
│    ↓                                                 │
│ 2. Usuario envía JWT + credenciales BP al endpoint │
│    (/api/auth/bp-login)                            │
│    ↓                                                 │
│ 3. API valida JWT (autorización)                   │
│    ↓                                                 │
│ 4. API llama a BPAutenticacion (SOAP)              │
│    ↓                                                 │
│ 5. Si es exitoso: Genera nuevo JWT con datos BP   │
│    ↓                                                 │
│ 6. Retorna nuevo JWT + información de usuario      │
└─────────────────────────────────────────────────────┘
```

---

## 📊 Diagrama de Integración

```
Cliente (Navegador/App)
    │
    ├─→ POST /api/auth/login
    │   └─→ Obtiene JWT_LOCAL
    │
    ├─→ POST /api/auth/bp-login (con JWT_LOCAL)
    │   └─→ API valida JWT_LOCAL
    │   └─→ API llama a BPAutenticacion (SOAP)
    │   └─→ Retorna JWT_BP (nuevo)
    │
    └─→ Usa JWT_BP para acceder a otros endpoints protegidos
```

---

## 🛠️ Troubleshooting

### Problema: Error 405 Method Not Allowed

**Causa**: El servicio SOAP de BPAutenticacion está rechazando la petición.

**Solución**:
1. Verificar que la URL `https://wsBPAutenticacion.banpais.hn/BPLogin.asmx` sea correcta
2. Verificar que los parámetros SOAP sean correctos
3. Contactar al administrador de BPAutenticacion

### Problema: Timeout (más de 30 segundos)

**Causa**: El servicio SOAP es lento o está no disponible.

**Solución**:
1. Verificar conectividad a `wsBPAutenticacion.banpais.hn`
2. Incrementar el timeout en el servicio (actualmente 30s)
3. Verificar con el administrador de BPAutenticacion

---

## 📝 Notas Importantes

✅ **El endpoint REQUIERE autorización JWT**
✅ **El JWT local es temporal** (60 minutos)
✅ **El JWT retornado es nuevo** y también válido por 60 minutos
✅ **Las credenciales BP no se almacenan** - Solo se usan para autenticar
✅ **Usar HTTPS en producción**
✅ **Nunca exponer el JWT en URLs** - Solo en headers

---

## 📞 Soporte

- **API Local**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`
- **Servicio BP**: `https://wsBPAutenticacion.banpais.hn/`

---

**Última actualización**: 18 de Enero de 2026

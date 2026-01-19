# 🚀 Inicio Rápido - GitHubTest2026 API

## Estado del Sistema

| Componente | Estado |
|-----------|--------|
| API | ✅ Ejecutándose en `http://localhost:5000` |
| Swagger UI | ✅ Disponible en `http://localhost:5000/swagger` |
| JWT | ✅ Configurado y listo |
| Base de Datos | ✅ Conectada y operativa |
| Autenticación | ✅ PBKDF2 + JWT implementado |

---

## En 5 Minutos

### 1. Abre Swagger
```
Dirección: http://localhost:5000/swagger
```

### 2. Crea un Usuario (sin token)
```
Endpoint: POST /api/clientes

{
  "usuario": "testuser",
  "contraseña": "Pass@1234",
  "nombre": "Usuario Test",
  "email": "test@example.com",
  "descripcion": "Mi primer usuario"
}
```

**Respuesta esperada:** Status 201 + datos del usuario creado

### 3. Inicia Sesión (sin token)
```
Endpoint: POST /api/auth/login

{
  "usuario": "testuser",
  "contraseña": "Pass@1234"
}
```

**Respuesta esperada:** 
```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "mensaje": "Login exitoso"
}
```

### 4. Copia el Token
Copia el valor del campo `token` (sin las comillas)

### 5. Autoriza en Swagger
1. Haz clic en el botón **"Authorize"** (arriba a la derecha)
2. Pega en el campo: `Bearer <tu_token_aqui>`
3. Haz clic en "Authorize"

### 6. Prueba un Endpoint Protegido
```
Endpoint: GET /api/clientes
(Sin body)
```

**Respuesta:** Lista de clientes ✅

---

## Validación de Contraseña

La contraseña debe cumplir estos requisitos:

```regex
^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{8,128}$
```

En términos sencillos:
- ✅ **Mínimo 8 caracteres**
- ✅ **Máximo 128 caracteres**
- ✅ **Una mayúscula** (A-Z)
- ✅ **Una minúscula** (a-z)
- ✅ **Un número** (0-9)
- ✅ **Un carácter especial** (!@#$%^&*)

**Ejemplo válido:** `Pass@1234`

---

## API Endpoints

### Sin Autenticación ✓

#### Crear Cliente
```
POST /api/clientes
```
Crea un nuevo cliente en el sistema.

#### Login
```
POST /api/auth/login
```
Obtiene un token JWT para usar endpoints protegidos.

### Con Autenticación 🔒

#### Listar Clientes
```
GET /api/clientes
```
Retorna la lista de todos los clientes.

#### Obtener Cliente por ID
```
GET /api/clientes/{id}
```
Obtiene un cliente específico.

#### Actualizar Cliente
```
PUT /api/clientes/{id}
```
Modifica los datos de un cliente.

#### Cambiar Contraseña
```
POST /api/clientes/{id}/cambiar-contraseña
```
Cambia la contraseña de un cliente.

#### Eliminar Cliente
```
DELETE /api/clientes/{id}
```
Elimina un cliente.

#### Estado de la API
```
GET /api/status
```
Información sobre el estado de la API.

---

## Estructura de Respuestas

### Éxito 2xx
```json
{
  "exito": true,
  "mensaje": "Operación completada",
  "datos": { /* datos de la entidad */ }
}
```

### Error 4xx
```json
{
  "exito": false,
  "error": "Descripción del error"
}
```

### Error 5xx
```json
{
  "error": "Error interno del servidor"
}
```

---

## Información de la Base de Datos

- **Servidor:** `DES-APLICABE01`
- **Base de Datos:** `DB_GitHubTest26`
- **Usuario:** `app_githubprueba`
- **Tabla:** `Clientes` (9 columnas)

### Esquema de Clientes

| Campo | Tipo | Notas |
|-------|------|-------|
| ClienteId | int | Clave primaria, auto-increment |
| Usuario | nvarchar(255) | Único, requerido |
| ContraseñaHash | nvarchar(500) | Hash PBKDF2 |
| Nombre | nvarchar(255) | Requerido |
| Email | nvarchar(255) | Único, requerido |
| Estado | nvarchar(50) | Valor por defecto: "Activo" |
| FechaCreacion | datetime2 | Automático |
| FechaModificacion | datetime2 | Nullable |
| Descripcion | nvarchar(500) | Nullable |

---

## Información del JWT

- **Algoritmo:** HS256 (HMAC SHA256)
- **Expiración:** 60 minutos
- **Formato:** Bearer token
- **Cálculo:** `HMACSHA256(header.payload, clave_secreta)`

### Claims Incluidos
```json
{
  "sub": "usuario",          // Subject (usuario)
  "jti": "uuid",             // JWT ID único
  "iat": 1234567890,         // Issued at (hora de generación)
  "exp": 1234571490,         // Expiration time
  "iss": "GitHubTest2026",   // Issuer
  "aud": "GitHubTest2026API",// Audience
  "email": "usuario@example.com",
  "scope": "api"
}
```

---

## Solución de Problemas

### "Requiere un usuario autenticado"
- **Causa:** No ingresaste el token en Swagger
- **Solución:** Haz clic en "Authorize" e ingresa el token

### "El token es inválido"
- **Causa:** Token expirado o malformado
- **Solución:** Obtén un token nuevo con `/api/auth/login`

### "Usuario no encontrado"
- **Causa:** El usuario no existe o está inactivo
- **Solución:** Crea un nuevo usuario o verifica el nombre

### "Contraseña inválida"
- **Causa:** No cumple los requisitos
- **Solución:** Usa: `Pass@1234` para pruebas

### CORS Error
- **Causa:** Acceso desde puerto diferente
- **Solución:** Accede desde `http://localhost:5000`

---

## Documentación Completa

Para más detalles, consulta:

- 📘 `README.md` - Documentación general
- 📙 `SWAGGER_JWT_GUIA.md` - Guía detallada de uso
- 📕 `JWT_SEGURIDAD_EXPLICACION.md` - Explicación de seguridad
- 📓 `SWAGGER_URLS.md` - URLs y endpoints
- 📔 `SETUP_COMPLETADO.md` - Estado del setup

---

## URLs Importantes

| Recurso | URL |
|---------|-----|
| API Base | `http://localhost:5000` |
| Swagger UI | `http://localhost:5000/swagger` |
| Swagger JSON | `http://localhost:5000/swagger/v1/swagger.json` |
| Raíz con info | `GET http://localhost:5000/` |

---

## ¡Ahora Sí, a Usarla! 🎉

Todo está configurado y listo. Solo:

1. Abre http://localhost:5000/swagger
2. Crea un usuario
3. Inicia sesión
4. Autoriza con el token
5. ¡Disfruta de tu API! 

¿Necesitas ayuda? Consulta los archivos de documentación.

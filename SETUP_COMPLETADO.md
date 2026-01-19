# ✅ API GitHubTest2026 - Swagger con JWT Configurado

## Estado Actual

✅ **API ejecutándose en:** `http://localhost:5000`  
✅ **Swagger UI disponible en:** `http://localhost:5000/swagger`  
✅ **Autenticación JWT:** Configurada y lista para usar  

---

## Características Habilitadas

### 1. Interfaz Swagger UI Completa
- Documentación interactiva de todos los endpoints
- Botón "Authorize" para ingresar token JWT
- Capacidad de probar todos los endpoints desde el navegador

### 2. Autenticación JWT
- Token Bearer en formato JWT
- Expiración de 60 minutos
- Esquema de seguridad configurado en Swagger

### 3. Endpoints Disponibles

#### Sin Autenticación (Public)
- `POST /api/clientes` - Crear nuevo cliente
- `POST /api/auth/login` - Obtener token JWT

#### Con Autenticación (Protegidos)
- `GET /api/clientes` - Listar todos los clientes
- `GET /api/clientes/{id}` - Obtener cliente por ID
- `PUT /api/clientes/{id}` - Actualizar cliente
- `POST /api/clientes/{id}/cambiar-contraseña` - Cambiar contraseña
- `DELETE /api/clientes/{id}` - Eliminar cliente
- `GET /api/status` - Ver estado de la API

---

## Flujo de Uso Rápido

### 1️⃣ Abre Swagger
```
http://localhost:5000/swagger
```

### 2️⃣ Crea un Cliente (sin autenticación)
- POST `/api/clientes`
- Body:
```json
{
  "usuario": "tuusuario",
  "contraseña": "Pass@1234",
  "nombre": "Tu Nombre",
  "email": "tu@email.com",
  "descripcion": "Descripción opcional"
}
```

### 3️⃣ Obtén el Token (sin autenticación)
- POST `/api/auth/login`
- Body:
```json
{
  "usuario": "tuusuario",
  "contraseña": "Pass@1234"
}
```
- Copia el valor del `token` de la respuesta

### 4️⃣ Autoriza en Swagger
- Haz clic en el botón **"Authorize"** (esquina superior derecha)
- Ingresa: `Bearer <tu_token_aqui>`
- Haz clic en "Authorize"

### 5️⃣ Usa los Endpoints Protegidos
- Ahora puedes usar GET `/api/clientes`, PUT, DELETE, etc.
- El token se enviará automáticamente en todas las requests

---

## Configuración de Seguridad

### Contraseña Requerida
- ✅ Mínimo 8 caracteres
- ✅ Máximo 128 caracteres
- ✅ Al menos una mayúscula (A-Z)
- ✅ Al menos una minúscula (a-z)
- ✅ Al menos un número (0-9)
- ✅ Al menos un carácter especial (!@#$%^&*)

### Hashing de Contraseña
- ✅ PBKDF2 SHA256
- ✅ 10,000 iteraciones
- ✅ Salt único de 16 bytes por contraseña

### Token JWT
- ✅ Algoritmo HS256 (HMAC SHA256)
- ✅ Validación de firma digital
- ✅ Validación de emisor (Issuer)
- ✅ Validación de audiencia (Audience)
- ✅ Validación de expiración
- ✅ Validación de tiempo de generación (iat)

---

## Base de Datos

- **Servidor:** `DES-APLICABE01`
- **Base de Datos:** `DB_GitHubTest26`
- **Usuario:** `app_githubprueba`
- **Tabla:** `Clientes`
- **Estado:** ✅ Creada y lista

---

## Documentación Adicional

Para más detalles sobre cómo usar Swagger con JWT, consulta:
- 📄 `SWAGGER_JWT_GUIA.md` - Guía paso a paso
- 📄 `SWAGGER_URLS.md` - Listado de endpoints
- 📄 `README.md` - Documentación general del proyecto

---

## Próximos Pasos

1. ✅ Crea un cliente en Swagger
2. ✅ Obtén un token
3. ✅ Autoriza en Swagger
4. ✅ Prueba los endpoints protegidos
5. ✅ Verifica que todo funciona correctamente

¡La API está lista para usar! 🚀

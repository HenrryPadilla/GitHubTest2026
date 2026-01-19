# Cómo Usar JWT en Swagger UI

## Paso 1: Crear un Cliente

1. En Swagger, localiza el endpoint: **POST /api/clientes**
2. Haz clic en "Try it out"
3. Ingresa los datos del cliente en el body:

```json
{
  "usuario": "cliente1",
  "contraseña": "Pass@1234",
  "nombre": "Cliente Prueba",
  "email": "cliente1@example.com",
  "descripcion": "Cliente de prueba"
}
```

**Nota:** La contraseña debe cumplir:
- Mínimo 8 caracteres, máximo 128
- Al menos una mayúscula
- Al menos una minúscula
- Al menos un número
- Al menos un carácter especial (!, @, #, $, %, ^, &, *, etc.)

4. Haz clic en "Execute"
5. Deberías obtener una respuesta 201 con los datos del cliente creado

---

## Paso 2: Obtener el Token JWT

1. Localiza el endpoint: **POST /api/auth/login**
2. Haz clic en "Try it out"
3. Ingresa las credenciales en el body:

```json
{
  "usuario": "cliente1",
  "contraseña": "Pass@1234"
}
```

4. Haz clic en "Execute"
5. En la respuesta, verás algo como:

```json
{
  "exito": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJjbGllbnRlMSIsImp0aSI6ImM4YzhhZjI2LWY4ZTItNGQyNC05MzQ0LTI2OTU1ZTdhODcyNyIsImlhdCI6MTcwODc0NjAwMCwiZXhwIjoxNzA4NzQ5NjAwfQ.abcdefghijklmnop...",
  "mensaje": "Login exitoso"
}
```

6. **Copia el valor del token** (sin las comillas)

---

## Paso 3: Autorizar en Swagger

1. En la interfaz de Swagger, busca el botón **"Authorize"** (generalmente en la esquina superior derecha)
2. Haz clic en él
3. Se abrirá un diálogo de seguridad
4. En el campo de entrada, ingresa:

```
Bearer <tu_token_jwt>
```

**Ejemplo completo:**
```
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJjbGllbnRlMSIsImp0aSI6ImM4YzhhZjI2LWY4ZTItNGQyNC05MzQ0LTI2OTU1ZTdhODcyNyIsImlhdCI6MTcwODc0NjAwMCwiZXhwIjoxNzA4NzQ5NjAwfQ.abcdefghijklmnop...
```

5. Haz clic en "Authorize"
6. Luego haz clic en "Close"

---

## Paso 4: Usa los Endpoints Protegidos

Ahora que estás autorizado, puedes usar todos los endpoints que requieren JWT:

### Obtener todos los clientes
- **GET /api/clientes**
- Haz clic en "Try it out" → "Execute"

### Obtener cliente por ID
- **GET /api/clientes/{clienteId}**
- Ingresa el ID (ejemplo: 1)
- Haz clic en "Try it out" → "Execute"

### Actualizar cliente
- **PUT /api/clientes/{clienteId}**
- Ingresa el ID y los datos a actualizar
- Haz clic en "Try it out" → "Execute"

### Cambiar contraseña
- **POST /api/clientes/{clienteId}/cambiar-contraseña**
- Ingresa el ID y las contraseñas (actual y nueva)
- Haz clic en "Try it out" → "Execute"

### Eliminar cliente
- **DELETE /api/clientes/{clienteId}**
- Ingresa el ID
- Haz clic en "Try it out" → "Execute"

### Ver estado de la API
- **GET /api/status**
- Haz clic en "Try it out" → "Execute"
- Retorna información del servidor

---

## Cerrar Sesión (Borrar Token)

1. Haz clic en el botón **"Authorize"** nuevamente
2. Haz clic en "Logout"
3. Se borrará el token y no podrás acceder a endpoints protegidos hasta que ingreses uno nuevo

---

## Notas Importantes

- El token JWT es válido por **60 minutos**
- Después de ese tiempo, necesitarás hacer login nuevamente
- El token está codificado en Base64 pero contiene información sensible
- No compartas tu token con nadie
- Si olvidas el token, simplemente haz login de nuevo

---

## Troubleshooting

**Error: "Requires an authenticated user"**
- Significa que no ingresaste el token
- Asegúrate de hacer clic en "Authorize" e ingresar el token correctamente

**Error: "The token is invalid"**
- El token ha expirado (más de 60 minutos)
- El token fue modificado o no es válido
- Solución: Haz login nuevamente

**Error: "CORS policy"**
- Puede ocurrir si accedes desde un puerto diferente
- Asegúrate de acceder desde http://localhost:5000/swagger

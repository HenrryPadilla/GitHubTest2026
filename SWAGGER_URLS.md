# URLs de la API GitHubTest2026

## Direcciones principales

- **API Base:** http://localhost:5000
- **Swagger UI:** http://localhost:5000/swagger
- **Swagger JSON:** http://localhost:5000/swagger/v1/swagger.json
- **Swagger Index:** http://localhost:5000/swagger/index.html

## Información de la API

- **Endpoint Raíz:** GET http://localhost:5000/
  - Retorna información general de la API

## Endpoints de Autenticación

- **Login:** POST http://localhost:5000/api/auth/login
  - Body: `{ "usuario": "...", "contraseña": "..." }`
  - Retorna: JWT token

## Endpoints de Clientes

### Crear Cliente
- **Crear:** POST http://localhost:5000/api/clientes
- **Body:** 
  ```json
  {
    "usuario": "cliente1",
    "contraseña": "Pass@1234",
    "nombre": "Cliente 1",
    "email": "cliente1@example.com",
    "descripcion": "Descripción del cliente"
  }
  ```

### Obtener Clientes
- **Listar Todos:** GET http://localhost:5000/api/clientes
  - **Requiere JWT:** ✓ (Header: Authorization: Bearer <token>)
  
- **Obtener por ID:** GET http://localhost:5000/api/clientes/{id}
  - **Requiere JWT:** ✓

### Actualizar Cliente
- **Actualizar:** PUT http://localhost:5000/api/clientes/{id}
  - **Requiere JWT:** ✓
  - **Body:**
    ```json
    {
      "nombre": "Nuevo nombre",
      "email": "newemail@example.com",
      "estado": true,
      "descripcion": "Nueva descripción"
    }
    ```

### Cambiar Contraseña
- **Cambiar Contraseña:** POST http://localhost:5000/api/clientes/{id}/cambiar-contraseña
  - **Requiere JWT:** ✓
  - **Body:**
    ```json
    {
      "contraseñaActual": "Pass@1234",
      "contraseñaNueva": "NewPass@5678"
    }
    ```

### Eliminar Cliente
- **Eliminar:** DELETE http://localhost:5000/api/clientes/{id}
  - **Requiere JWT:** ✓

## Endpoints Protegidos

- **Estado:** GET http://localhost:5000/api/status
  - **Requiere JWT:** ✓
  - Retorna: Estado de la API

## Notas

- La contraseña debe tener:
  - Mínimo 8 caracteres, máximo 128
  - Al menos una mayúscula
  - Al menos una minúscula
  - Al menos un número
  - Al menos un carácter especial
  
- El JWT es válido por 60 minutos
- En el header Authorization: `Authorization: Bearer <tu_token_jwt>`

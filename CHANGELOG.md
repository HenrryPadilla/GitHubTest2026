# CHANGELOG - GitHubTest2026 API

Todos los cambios notables de este proyecto se documentarán en este archivo.

El formato se basa en [Keep a Changelog](https://keepachangelog.com/es-ES/1.0.0/).

---

## [1.0.0] - 2026-01-18

### Agregado

#### Funcionalidades Principales
- ✅ Minimal API con .NET 10
- ✅ CRUD completo de Clientes
- ✅ Autenticación JWT sin requisito previo de token
- ✅ Endpoint de status que requiere JWT
- ✅ Interfaz Swagger completa

#### Seguridad
- ✅ Hash PBKDF2 con SHA256 para contraseñas
- ✅ JWT con validación completa (firma, issuer, audience, lifetime)
- ✅ Validación de contraseñas fuertes (mayúsculas, minúsculas, números, especiales)
- ✅ Protección contra inyección SQL (Entity Framework Core)
- ✅ CORS configurado restrictivamente
- ✅ Validación de entrada en todos los endpoints
- ✅ Índices únicos en Usuario y Email
- ✅ Errores genéricos para no exponer información sensible

#### Estructura de Proyecto
- ✅ Patrón Interfaz-Servicio para inyección de dependencias
- ✅ DTOs para separar capas
- ✅ Entity Framework Core con SQL Server
- ✅ Migraciones automáticas
- ✅ Configuración centralizada (appsettings.json)

#### Documentación
- ✅ README.md completo
- ✅ MIGRACIONES.md con guía de Entity Framework
- ✅ TESTS.md con ejemplos de cURL y Postman
- ✅ DESPLIEGUE_IIS.md guía paso a paso
- ✅ SEGURIDAD.md análisis de vulnerabilidades
- ✅ REQUISITOS.md especificaciones de sistema
- ✅ CHANGELOG.md (este archivo)

#### Herramientas Auxiliares
- ✅ Script PowerShell para setup (GitHubTest2026-Setup.ps1)
- ✅ Configuración para desarrollo, staging y producción
- ✅ launchSettings.json para múltiples profiles

#### Servicios
- ✅ SecurityService: Hash PBKDF2
- ✅ JwtService: Generación y validación de JWT
- ✅ ClienteService: Lógica de negocio de clientes

#### Endpoints

**Autenticación**:
```
POST /api/auth/login - Generar JWT
```

**CRUD Clientes**:
```
POST /api/clientes - Crear cliente (sin JWT)
GET /api/clientes - Obtener todos (requiere JWT)
GET /api/clientes/{id} - Obtener por ID (requiere JWT)
PUT /api/clientes/{id} - Actualizar (requiere JWT)
DELETE /api/clientes/{id} - Eliminar (requiere JWT)
POST /api/clientes/{id}/change-password - Cambiar contraseña (requiere JWT)
```

**Estado**:
```
GET /api/status - Estado de API (requiere JWT)
GET / - Información general (sin JWT)
```

### Configurado

- ✅ ConnectionString: DES-APLICABE01, DB_GitHubTest26
- ✅ JWT: 60 minutos expiración
- ✅ Logging: Información en desarrollo, Advertencia en producción
- ✅ CORS: localhost (3000, 4200)
- ✅ Swagger/OpenAPI: Interfaz completa

---

## Roadmap Futuro

### Versión 1.1 (Planeado)
- [ ] Rate Limiting por IP
- [ ] Validación de email con confirmación
- [ ] Recuperación de contraseña
- [ ] Auditoría de cambios
- [ ] Paginación en listados

### Versión 1.2 (Planeado)
- [ ] Roles y permisos (RBAC)
- [ ] Refresh tokens
- [ ] 2FA (Two-Factor Authentication)
- [ ] Historial de login
- [ ] Caché distribuido (Redis)

### Versión 2.0 (Planeado)
- [ ] Microservicios
- [ ] GraphQL
- [ ] gRPC
- [ ] Event sourcing
- [ ] CQRS pattern

---

## Notas de Desarrollo

### Estructura del Código
```
GitHubTest2026/
├── Models/              # Entidades de BD
├── Data/               # DbContext
├── Services/           # Lógica de negocio
├── DTOs/               # Transfer Objects
├── Migrations/         # EF Core Migrations
├── Program.cs          # Configuración principal
└── appsettings.json    # Configuración
```

### Patrones Utilizados
- **Dependency Injection**: Inyección de dependencias nativa de .NET
- **Repository Pattern**: A través de Entity Framework
- **DTO Pattern**: Separación de capas
- **Service Pattern**: Lógica centralizada

### Tecnologías
- .NET 10 (LTS)
- Entity Framework Core 10
- JWT Bearer
- Swagger/OpenAPI
- SQL Server

### Testing
Se recomienda agregar:
- xUnit para unit tests
- Moq para mocks
- Integration tests

---

## Problemas Conocidos

Ninguno identificado en versión 1.0.0

---

## Contribuyentes

- GitHub Copilot - Enero 2026

---

## Licencia

MIT

---

## Cómo Contribuir

1. Fork el repositorio
2. Crear rama feature (`git checkout -b feature/AmazingFeature`)
3. Commit cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir Pull Request

---

## Soporte

Para problemas, crear un Issue en GitHub con:
- Descripción clara del problema
- Pasos para reproducir
- Logs relevantes
- Versión de .NET
- SO utilizado

---

Última actualización: 18 de Enero de 2026

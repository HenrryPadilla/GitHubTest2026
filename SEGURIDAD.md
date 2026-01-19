# Documentación de Seguridad - GitHubTest2026 API

## Vulnerabilidades Mitigadas

### 1. **Inyección SQL**
✅ **Mitigación**: 
- Entity Framework Core con LINQ evita inyección SQL
- Parámetros enlazados automáticamente
- Sin concatenación de strings en queries

**Código Seguro**:
```csharp
var cliente = await _context.Clientes
    .FirstOrDefaultAsync(c => c.Usuario == usuario); // Parametrizado
```

---

### 2. **Contraseñas Débiles**
✅ **Mitigación**:
- Validación regex de contraseñas en DTOs
- Requisitos mínimos: 8-128 caracteres
- Obligatorio: mayúsculas, minúsculas, números, caracteres especiales

**Regex**:
```regex
^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$
```

---

### 3. **Almacenamiento Inseguro de Contraseñas**
✅ **Mitigación**:
- Algoritmo: **PBKDF2 con SHA256**
- Salt único de 16 bytes por contraseña
- 10,000 iteraciones para resistir ataques de fuerza bruta
- Hash de 20 bytes (160 bits)

**Proceso**:
```
1. Generar salt aleatorio (16 bytes)
2. Derivar hash con PBKDF2 (SHA256, 10,000 iteraciones)
3. Concatenar salt + hash
4. Codificar en Base64 para almacenar
```

---

### 4. **JWT Débil o Mal Configurado**
✅ **Mitigación**:
- Algoritmo: **HMAC SHA256**
- Clave mínima: 32 caracteres
- Validación completa:
  - Firma verificada
  - Issuer validado
  - Audience validado
  - Lifetime validado
- Token expira en 60 minutos (configurable)
- Claims específicos incluidos

**Validación Completa**:
```csharp
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = key,
    ValidateIssuer = true,
    ValidIssuer = "GitHubTest2026",
    ValidateAudience = true,
    ValidAudience = "GitHubTest2026API",
    ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero,
    RequireExpirationTime = true
};
```

---

### 5. **CORS Abierto**
✅ **Mitigación**:
- CORS restrictivo: solo localhost
- Configuración:
  - Origins: http://localhost, http://localhost:3000, http://localhost:4200
  - Métodos: Todos permitidos
  - Headers: Todos permitidos
  - Credentials: Permitido

**Código**:
```csharp
options.AddPolicy("AllowLocalhost", policy =>
{
    policy.WithOrigins("http://localhost", "http://localhost:3000", "http://localhost:4200")
          .AllowAnyMethod()
          .AllowAnyHeader()
          .AllowCredentials();
});
```

---

### 6. **Exposición de Información Sensible**
✅ **Mitigación**:
- DTOs no exponen hash de contraseñas
- Errores genéricos en respuestas de autenticación
- Logs configurados para producción (solo advertencias)
- Sin stack traces en producción

**Ejemplo - Login Fallido**:
```json
{}  // Respuesta 401 genérica, sin detalles
```

---

### 7. **Enumeración de Usuarios**
✅ **Mitigación**:
- La respuesta de login no revela si usuario existe
- Validación silenciosa de credenciales
- Mismo tiempo de respuesta para credenciales válidas e inválidas

---

### 8. **Race Conditions**
✅ **Mitigación**:
- Validaciones de unicidad antes de insertar
- Índices únicos en base de datos (Usuario, Email)
- Transacciones implícitas de Entity Framework

**En BD**:
```sql
CREATE UNIQUE INDEX UC_Clientes_Usuario ON Clientes(Usuario);
CREATE UNIQUE INDEX UC_Clientes_Email ON Clientes(Email);
```

---

### 9. **Validación de Entrada Insuficiente**
✅ **Mitigación**:
- Data Annotations en todos los DTOs
- Validación servidor-side obligatoria
- Longitudes máximas especificadas
- Formato de email validado
- Regex para contraseñas

**Ejemplo DTO**:
```csharp
[Required]
[StringLength(255, MinimumLength = 3)]
public string Usuario { get; set; }

[EmailAddress]
public string Email { get; set; }
```

---

### 10. **Falta de Autenticación/Autorización**
✅ **Mitigación**:
- JWT requerido en endpoints sensibles
- Atributo `[Authorize]` en endpoints protegidos
- Login sin requisito de JWT previo
- Claims específicos para autorización futura

---

### 11. **HTTPS No Obligatorio**
✅ **Mitigación**:
- En producción: `app.UseHttpsRedirection();`
- Certificado SSL/TLS requerido en IIS
- Solo se acepta HTTPS

---

### 12. **Error Handling Inseguro**
✅ **Mitigación**:
- Try-catch en todos los endpoints
- Respuestas seguras sin información interna
- Logging seguro en servidor
- En desarrollo: información detallada
- En producción: información genérica

**Ejemplo**:
```csharp
catch (Exception ex)
{
    // No exponer detalles de excepción
    return Results.StatusCode(StatusCodes.Status500InternalServerError);
}
```

---

## Recomendaciones Adicionales para Producción

### 1. **Cambiar Clave Secreta JWT**

Antes de desplegar:
```json
"Jwt": {
  "SecretKey": "Tu-Clave-Segura-Mínimo-32-Caracteres-AleatoriaFuerte!@#$%^&*()"
}
```

Generar clave aleatoria segura:
```powershell
[System.Convert]::ToBase64String((1..32 | ForEach-Object { [byte](Get-Random -Minimum 0 -Maximum 256) }))
```

---

### 2. **Habilitar HTTPS Solo**

En `appsettings.Production.json`:
```json
"ASPNETCORE_URLS": "https://+:443"
```

---

### 3. **Configurar Certificado SSL**

En Windows Server:
- Let's Encrypt (gratuito)
- Certificado corporativo
- Auto-renovación

---

### 4. **Usar Azure Key Vault o similares**

Para almacenar:
- Clave JWT secreta
- Credenciales de BD
- Configuración sensible

---

### 5. **Implementar Rate Limiting**

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

---

### 6. **Implementar Logging Centralizado**

Opciones:
- Application Insights
- Serilog
- ELK Stack

---

### 7. **Realizar Auditoría de Cambios**

Agregar tabla de auditoría:
```sql
CREATE TABLE AuditoriaClientes (
    AuditoriaId INT PRIMARY KEY IDENTITY,
    ClienteId INT,
    Accion VARCHAR(50),
    FechaHora DATETIME DEFAULT GETUTCDATE(),
    UsuarioModificador VARCHAR(255),
    DetallesAntes VARCHAR(MAX),
    DetallesDespues VARCHAR(MAX)
);
```

---

### 8. **Implementar Backup Automático**

```sql
BACKUP DATABASE DB_GitHubTest26 
TO DISK = 'C:\Backups\DB_GitHubTest26_'
    + CONVERT(VARCHAR, GETDATE(), 112) + '.bak';
```

---

### 9. **Monitorear y Alertas**

- Alertas de fallos de login repetidos
- Alertas de cambios de contraseña
- Alertas de errores 5xx
- Monitoreo de rendimiento

---

### 10. **Testing de Seguridad**

- Realizar penetration testing
- OWASP Top 10 review
- Análisis de dependencias con `dotnet list package --vulnerable`

---

## Cumplimiento de Estándares

### ✅ OWASP Top 10

| Vulnerabilidad | Mitigación |
|---|---|
| Injection | EF Core + LINQ |
| Broken Auth | JWT + PBKDF2 + Validación |
| Sensitive Data | Sin exposición de contraseñas |
| XML External Entities | No aplica (API JSON) |
| Broken Access Control | JWT + [Authorize] |
| Security Misconfiguration | Logging, HTTPS, Headers |
| XSS | API JSON, no HTML |
| Insecure Deserialization | JSON schema validation |
| Using Components with Vulnerabilities | Mantener NuGet actualizado |
| Insufficient Logging | Logging configurado |

### ✅ NIST Cybersecurity Framework

- **Identificar**: Inventario de activos
- **Proteger**: Autenticación, cifrado, validación
- **Detectar**: Logging y monitoreo
- **Responder**: Plan de incidentes
- **Recuperar**: Backups automáticos

---

## Checklist de Seguridad Pre-Producción

- [ ] Cambiar clave JWT secreta
- [ ] Certificado SSL/TLS instalado
- [ ] HTTPS obligatorio
- [ ] Base de datos en servidor seguro
- [ ] Backups automáticos configurados
- [ ] Logging centralizado
- [ ] Rate limiting habilitado
- [ ] CORS configurado restrictivamente
- [ ] Firewall configurado
- [ ] Monitoreo y alertas activos
- [ ] Penetration testing completado
- [ ] Dependencias NuGet actualizadas
- [ ] Documentación de seguridad revisada
- [ ] Plan de respuesta a incidentes

---

Última actualización: 18 de Enero de 2026

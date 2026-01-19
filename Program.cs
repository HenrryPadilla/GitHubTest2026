using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using GitHubTest2026.Data;
using GitHubTest2026.DTOs;
using GitHubTest2026.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// CONFIGURACIÓN DE SERVICIOS
// ============================================

// Configurar base de datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
);

// Registrar servicios
builder.Services.AddScoped<ISecurityService, SecurityService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IBPAuthenticationService, BPAuthenticationService>();

// Agregar HttpClient para BPAuthenticationService
builder.Services.AddHttpClient<IBPAuthenticationService, BPAuthenticationService>()
    .ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
    })
    .SetHandlerLifetime(TimeSpan.FromMinutes(5));

// Configurar autenticación JWT
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] 
    ?? throw new InvalidOperationException("La clave secreta JWT no está configurada en appsettings.json");

if (jwtSecretKey.Length < 32)
    throw new InvalidOperationException("La clave secreta JWT debe tener al menos 32 caracteres");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "GitHubTest2026",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "GitHubTest2026API",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RequireExpirationTime = true
        };
    });

// Configurar autorización
builder.Services.AddAuthorization();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins("http://localhost", "http://localhost:5000", "http://localhost:3000", "http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GitHubTest2026 API",
        Version = "v1.0",
        Description = "API REST con autenticación JWT y CRUD de Clientes"
    });

    // Configurar esquema de seguridad JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Ingresa tu token JWT. Ejemplo: Bearer eyJhbGciOiJIUzI1NiIs..."
    });

    // Aplicar requisito de seguridad a todos los endpoints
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
});


var app = builder.Build();

// ============================================
// MIDDLEWARE Y CONFIGURACIÓN DE LA APLICACIÓN
// ============================================

// Usar Swagger (en todos los ambientes para facilitar desarrollo)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "GitHubTest2026 API v1.0");
});

app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("AllowLocalhost");
app.UseAuthentication();
app.UseAuthorization();

// ============================================
// ENDPOINTS DE LA API
// ============================================

// ============================================
// 1. ENDPOINTS DE AUTENTICACIÓN (Sin JWT requerido)
// ============================================

/// <summary>
/// Autentica un cliente y retorna un JWT
/// </summary>
app.MapPost("/api/auth/login", async (AuthLoginDto dto, IClienteService clienteService, IJwtService jwtService) =>
{
    try
    {
        var cliente = await clienteService.ValidateClienteCredentialsAsync(dto.Usuario, dto.Contraseña);

        if (cliente == null)
            return Results.Unauthorized();

        var token = jwtService.GenerateToken(cliente.ClienteId, cliente.Usuario, cliente.Email);

        var response = new AuthResponseDto
        {
            Exito = true,
            Token = token,
            Mensaje = "Autenticación exitosa",
            ExpiracionToken = jwtService.GetTokenExpiration()
        };

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("Login")
.Produces<AuthResponseDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized)
.WithSummary("Autentica un cliente")
.WithDescription("Retorna un JWT si las credenciales son válidas");

/// <summary>
/// Autentica un usuario contra el servicio web BPAutenticacion y retorna JWT
/// </summary>
app.MapPost("/api/auth/bp-login", async (BPAuthLoginDto dto, IBPAuthenticationService bpAuthService, IJwtService jwtService, ClaimsPrincipal user) =>
{
    try
    {
        // Validar que el usuario esté autenticado (Bearer token presente)
        if (user?.Identity?.IsAuthenticated != true)
        {
            return Results.Json(new { error = true, mensaje = "Token de autenticación requerido" }, statusCode: 401);
        }

        // Validar entrada
        if (string.IsNullOrWhiteSpace(dto.Usuario) || string.IsNullOrWhiteSpace(dto.Contraseña) || string.IsNullOrWhiteSpace(dto.Grupo))
            return Results.BadRequest(new { error = "Usuario, contraseña y grupo son requeridos" });

        // Llamar al servicio de autenticación de BPAutenticacion
        var (valido, nombreUsuario, usuarioAD, codigoEmpleado, mensaje) = await bpAuthService.AuthenticateAsync(
            dto.Usuario,
            dto.Contraseña,
            dto.Grupo
        );

        if (!valido)
        {
            return Results.Json(new { error = true, mensaje = mensaje ?? "Autenticación fallida contra BPAutenticacion" }, statusCode: 401);
        }

        // Retornar solo los datos del usuario autenticado en BPAutenticacion (sin generar nuevo JWT)
        var response = new
        {
            exito = true,
            mensaje = "Autenticación exitosa contra BPAutenticacion",
            nombreUsuario = nombreUsuario,
            usuarioAD = usuarioAD,
            codigoEmpleado = codigoEmpleado
        };

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = true, mensaje = $"Error al autenticar: {ex.Message}" });
    }
})
.WithName("BPLogin")
.RequireAuthorization()
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status400BadRequest)
.WithSummary("Autentica usuario con BPAutenticacion (requiere JWT válido)")
.WithDescription("Autentica usuario contra el Web Service BPAutenticacion de BANPAIS usando un Bearer token válido. Retorna solo los datos del usuario autenticado en BPAutenticacion.");

// ============================================
// 2. ENDPOINTS DE CLIENTES - CRUD
// ============================================

/// <summary>
/// Crea un nuevo cliente
/// </summary>
app.MapPost("/api/clientes", async (CreateClienteDto dto, IClienteService clienteService) =>
{
    try
    {
        var cliente = await clienteService.CreateClienteAsync(dto);
        return Results.Created($"/api/clientes/{cliente.ClienteId}", cliente);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("CreateCliente")

.Produces<ClienteDto>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest)
.WithSummary("Crea un nuevo cliente")
.WithDescription("Registra un nuevo cliente en el sistema");

/// <summary>
/// Obtiene todos los clientes (requiere JWT)
/// </summary>
app.MapGet("/api/clientes", async (IClienteService clienteService) =>
{
    try
    {
        var clientes = await clienteService.GetAllClientesAsync();
        return Results.Ok(clientes);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetAllClientes")

.Produces<IEnumerable<ClienteDto>>(StatusCodes.Status200OK)
.RequireAuthorization()
.WithSummary("Obtiene todos los clientes")
.WithDescription("Retorna la lista de todos los clientes registrados");

/// <summary>
/// Obtiene un cliente por ID (requiere JWT)
/// </summary>
app.MapGet("/api/clientes/{clienteId}", async (int clienteId, IClienteService clienteService) =>
{
    if (clienteId <= 0)
        return Results.BadRequest(new { error = "El ID debe ser mayor a 0" });

    try
    {
        var cliente = await clienteService.GetClienteByIdAsync(clienteId);

        if (cliente == null)
            return Results.NotFound(new { error = $"Cliente con ID {clienteId} no encontrado" });

        return Results.Ok(cliente);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetClienteById")

.Produces<ClienteDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.RequireAuthorization()
.WithSummary("Obtiene un cliente por ID")
.WithDescription("Retorna los datos de un cliente específico");

/// <summary>
/// Actualiza un cliente (requiere JWT)
/// </summary>
app.MapPut("/api/clientes/{clienteId}", async (int clienteId, UpdateClienteDto dto, IClienteService clienteService) =>
{
    if (clienteId <= 0)
        return Results.BadRequest(new { error = "El ID debe ser mayor a 0" });

    try
    {
        var cliente = await clienteService.UpdateClienteAsync(clienteId, dto);
        return Results.Ok(cliente);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("UpdateCliente")

.Produces<ClienteDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.RequireAuthorization()
.WithSummary("Actualiza un cliente")
.WithDescription("Actualiza los datos de un cliente existente");

/// <summary>
/// Elimina un cliente (requiere JWT)
/// </summary>
app.MapDelete("/api/clientes/{clienteId}", async (int clienteId, IClienteService clienteService) =>
{
    if (clienteId <= 0)
        return Results.BadRequest(new { error = "El ID debe ser mayor a 0" });

    try
    {
        await clienteService.DeleteClienteAsync(clienteId);
        return Results.NoContent();
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("DeleteCliente")

.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound)
.RequireAuthorization()
.WithSummary("Elimina un cliente")
.WithDescription("Elimina un cliente del sistema");

/// <summary>
/// Cambia la contraseña de un cliente (requiere JWT)
/// </summary>
app.MapPost("/api/clientes/{clienteId}/change-password", async (int clienteId, ChangePasswordDto dto, IClienteService clienteService) =>
{
    if (clienteId <= 0)
        return Results.BadRequest(new { error = "El ID debe ser mayor a 0" });

    try
    {
        await clienteService.ChangePasswordAsync(clienteId, dto);
        return Results.Ok(new { mensaje = "Contraseña actualizada exitosamente" });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("ChangePassword")

.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.RequireAuthorization()
.WithSummary("Cambia la contraseña")
.WithDescription("Permite a un cliente cambiar su contraseña");

// ============================================
// 3. ENDPOINTS DE ESTADO
// ============================================

/// <summary>
/// Valida el estado de la API (requiere JWT)
/// </summary>
app.MapGet("/api/status", (IJwtService jwtService) =>
{
    try
    {
        var response = new StatusResponseDto
        {
            Estado = "OK",
            Mensaje = "La API GitHubTest2026 está funcionando correctamente",
            Timestamp = DateTime.UtcNow,
            Versión = "1.0.0"
        };

        return Results.Ok(response);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetStatus")

.Produces<StatusResponseDto>(StatusCodes.Status200OK)
.RequireAuthorization()
.WithSummary("Estado de la API")
.WithDescription("Valida que la API está funcionando correctamente (requiere JWT válido)");

// ============================================
// ENDPOINT RAÍZ
// ============================================

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        nombre = "GitHubTest2026 API",
        versión = "1.0.0",
        descripción = "API Minimal para gestión de clientes con autenticación JWT",
        documentación = "/swagger/index.html",
        endpoints = new
        {
            autenticacion = new { post = "/api/auth/login" },
            clientes = new
            {
                get = "/api/clientes",
                getById = "/api/clientes/{clienteId}",
                post = "/api/clientes",
                put = "/api/clientes/{clienteId}",
                delete = "/api/clientes/{clienteId}",
                changePassword = "POST /api/clientes/{clienteId}/change-password"
            },
            estado = new { get = "/api/status" }
        }
    });
})
.WithName("Root")

.WithSummary("Información de la API");

app.Run();

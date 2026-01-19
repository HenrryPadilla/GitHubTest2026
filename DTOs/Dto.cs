using System.ComponentModel.DataAnnotations;

namespace GitHubTest2026.DTOs;

/// <summary>
/// DTO para crear un nuevo Cliente
/// </summary>
public class CreateClienteDto
{
    [Required(ErrorMessage = "El usuario es requerido")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 255 caracteres")]
    public string Usuario { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es requerida")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "La contraseña debe contener mayúsculas, minúsculas, números y caracteres especiales")]
    public string Contraseña { get; set; } = null!;

    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 255 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }
}

/// <summary>
/// DTO para actualizar un Cliente
/// </summary>
public class UpdateClienteDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 255 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string? Estado { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }
}

/// <summary>
/// DTO para cambiar contraseña
/// </summary>
public class ChangePasswordDto
{
    [Required(ErrorMessage = "La contraseña actual es requerida")]
    public string ContraseñaActual { get; set; } = null!;

    [Required(ErrorMessage = "La nueva contraseña es requerida")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "La contraseña debe contener mayúsculas, minúsculas, números y caracteres especiales")]
    public string ContraseñaNueva { get; set; } = null!;
}

/// <summary>
/// DTO para visualizar un Cliente (respuesta)
/// </summary>
public class ClienteDto
{
    public int ClienteId { get; set; }
    public string Usuario { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public string? Descripcion { get; set; }
}

/// <summary>
/// DTO para autenticación (Login)
/// </summary>
public class AuthLoginDto
{
    [Required(ErrorMessage = "El usuario es requerido")]
    public string Usuario { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es requerida")]
    public string Contraseña { get; set; } = null!;
}

/// <summary>
/// DTO para respuesta de JWT
/// </summary>
public class AuthResponseDto
{
    public bool Exito { get; set; }
    public string? Token { get; set; }
    public string? Mensaje { get; set; }
    public DateTime? ExpiracionToken { get; set; }
}

/// <summary>
/// DTO para respuesta de estado
/// </summary>
public class StatusResponseDto
{
    public string Estado { get; set; } = "OK";
    public string Mensaje { get; set; } = "La API está funcionando correctamente";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Versión { get; set; } = "1.0.0";
}

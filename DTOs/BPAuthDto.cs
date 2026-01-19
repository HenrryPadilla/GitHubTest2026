namespace GitHubTest2026.DTOs;

/// <summary>
/// DTO para autenticar usuario con el servicio web de BPAutenticacion
/// </summary>
public class BPAuthLoginDto
{
    /// <summary>
    /// Usuario o username
    /// </summary>
    public required string Usuario { get; set; }

    /// <summary>
    /// Contraseña del usuario
    /// </summary>
    public required string Contraseña { get; set; }

    /// <summary>
    /// Grupo del usuario (ej: OPERACIONES, ADMINISTRACION, etc.)
    /// </summary>
    public required string Grupo { get; set; }
}

/// <summary>
/// DTO para la respuesta de autenticación del servicio web
/// </summary>
public class BPAuthResponseDto
{
    public bool Exito { get; set; }
    public string? Mensaje { get; set; }
    public string? Token { get; set; }
    public string? NombreUsuario { get; set; }
    public string? UsuarioAD { get; set; }
    public string? CodigoEmpleado { get; set; }
}

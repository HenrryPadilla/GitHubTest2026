using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GitHubTest2026.Services;

/// <summary>
/// Interfaz para el servicio JWT
/// </summary>
public interface IJwtService
{
    string GenerateToken(int clienteId, string usuario, string email);
    ClaimsPrincipal? ValidateToken(string token);
    DateTime GetTokenExpiration();
}

/// <summary>
/// Servicio para generar y validar JWT
/// </summary>
public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly string _secretKey;
    private readonly int _expirationMinutes;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        
        _secretKey = _configuration["Jwt:SecretKey"] 
            ?? throw new InvalidOperationException("La clave secreta JWT no está configurada");
        
        if (_secretKey.Length < 32)
            throw new InvalidOperationException("La clave secreta JWT debe tener al menos 32 caracteres");

        _expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");
    }

    /// <summary>
    /// Genera un token JWT
    /// </summary>
    public string GenerateToken(int clienteId, string usuario, string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, clienteId.ToString()),
            new Claim(ClaimTypes.Name, usuario),
            new Claim(ClaimTypes.Email, email),
            new Claim("aud", "GitHubTest2026API"),
            new Claim("scope", "api"),
            new Claim("iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "GitHubTest2026",
            audience: _configuration["Jwt:Audience"] ?? "GitHubTest2026API",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Valida un token JWT
    /// </summary>
    public ClaimsPrincipal? ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        try
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"] ?? "GitHubTest2026",
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"] ?? "GitHubTest2026API",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return principal;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Obtiene la fecha de expiración del token
    /// </summary>
    public DateTime GetTokenExpiration()
    {
        return DateTime.UtcNow.AddMinutes(_expirationMinutes);
    }
}

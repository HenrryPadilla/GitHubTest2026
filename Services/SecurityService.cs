using System.Security.Cryptography;
using System.Text;

namespace GitHubTest2026.Services;

/// <summary>
/// Interfaz para el servicio de seguridad
/// </summary>
public interface ISecurityService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

/// <summary>
/// Servicio de seguridad para hash de contraseñas usando PBKDF2
/// </summary>
public class SecurityService : ISecurityService
{
    private const int SaltSize = 16; // 128 bits
    private const int HashSize = 20; // 160 bits
    private const int Iterations = 10000;

    /// <summary>
    /// Realiza el hash de una contraseña usando PBKDF2
    /// </summary>
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("La contraseña no puede estar vacía", nameof(password));

        byte[] salt = new byte[SaltSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // Usar Rfc2898DeriveBytes para generar hash
        byte[] hash = new byte[HashSize];
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
        {
            hash = pbkdf2.GetBytes(HashSize);
        }

        byte[] hashWithSalt = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashWithSalt, 0, SaltSize);
        Array.Copy(hash, 0, hashWithSalt, SaltSize, HashSize);
        return Convert.ToBase64String(hashWithSalt);
    }

    /// <summary>
    /// Verifica que una contraseña coincida con su hash
    /// </summary>
    public bool VerifyPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        if (string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            byte[] hashWithSalt = Convert.FromBase64String(hash);

            if (hashWithSalt.Length != SaltSize + HashSize)
                return false;

            byte[] salt = new byte[SaltSize];
            Array.Copy(hashWithSalt, 0, salt, 0, SaltSize);

            byte[] computedHash = new byte[HashSize];
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                computedHash = pbkdf2.GetBytes(HashSize);
            }
            
            for (int i = 0; i < HashSize; i++)
            {
                if (hashWithSalt[i + SaltSize] != computedHash[i])
                    return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }
}

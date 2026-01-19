using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GitHubTest2026.Models;

/// <summary>
/// Modelo de Cliente para la API
/// </summary>
[Table("Clientes")]
public class Cliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ClienteId { get; set; }

    [Required]
    [StringLength(255)]
    [Column(TypeName = "VARCHAR(255)")]
    public string Usuario { get; set; } = null!;

    [Required]
    [StringLength(500)]
    [Column(TypeName = "VARCHAR(500)")]
    public string ContraseñaHash { get; set; } = null!;

    [Required]
    [StringLength(255)]
    [Column(TypeName = "VARCHAR(255)")]
    public string Nombre { get; set; } = null!;

    [Required]
    [StringLength(255)]
    [EmailAddress]
    [Column(TypeName = "VARCHAR(255)")]
    public string Email { get; set; } = null!;

    [Required]
    [Column(TypeName = "VARCHAR(50)")]
    public string Estado { get; set; } = "Activo";

    [Required]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime? FechaModificacion { get; set; }

    [StringLength(500)]
    [Column(TypeName = "VARCHAR(500)")]
    public string? Descripcion { get; set; }
}

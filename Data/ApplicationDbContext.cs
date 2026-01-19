using Microsoft.EntityFrameworkCore;
using GitHubTest2026.Models;

namespace GitHubTest2026.Data;

/// <summary>
/// Contexto de base de datos para GitHubTest2026 API
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la tabla Clientes
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId);

            entity.HasIndex(e => e.Usuario)
                .IsUnique();

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.Usuario)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.ContraseñaHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Activo");

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);
        });
    }
}

using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using GitHubTest2026.Data;

namespace GitHubTest2026;

/// <summary>
/// Factory para crear instancias de ApplicationDbContext en tiempo de diseño
/// Necesario para que Entity Framework Core pueda crear migraciones
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        optionsBuilder.UseSqlServer(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}

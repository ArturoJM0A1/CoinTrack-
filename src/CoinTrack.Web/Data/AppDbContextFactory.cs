using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CoinTrack.Web.Data;

/// <summary>
/// Crea el contexto cuando se ejecutan comandos de diseño como dotnet ef migrations.
/// No inicia el servidor web ni utiliza la base de datos activa de la aplicación.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Se usa una ruta de datos de diseño separada para que las herramientas
        // de migración no creen ni modifiquen la base de datos de uso diario.
        var databasePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CoinTrack",
            "cointrack.design.db");

        var directory = Path.GetDirectoryName(databasePath)!;
        Directory.CreateDirectory(directory);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={databasePath};Foreign Keys=True")
            .Options;

        return new AppDbContext(options);
    }
}

using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Data;

/// <summary>Inicializa el esquema aplicando todas las migraciones pendientes.</summary>
public static class DbInitializer
{
    public static Task InitializeAsync(AppDbContext database, CancellationToken cancellationToken = default)
    {
        // Migrate conserva los registros existentes y aplica solo los cambios
        // descritos por las migraciones que todavía no se han ejecutado.
        return database.Database.MigrateAsync(cancellationToken);
    }
}

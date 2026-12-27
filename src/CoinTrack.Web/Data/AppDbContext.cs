using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Data;

/// <summary>
/// Contexto principal de EF Core. Expone las tablas y delega la configuración
/// de columnas, índices y relaciones a MigrationModelBuilder.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Cada DbSet representa una tabla consultable y modificable mediante EF Core.
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        MigrationModelBuilder.Configure(modelBuilder);
}

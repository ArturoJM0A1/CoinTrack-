using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Data;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        MigrationModelBuilder.Configure(modelBuilder);
}

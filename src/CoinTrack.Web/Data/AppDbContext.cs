using System.Globalization;
using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
namespace CoinTrack.Web.Data;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var money = new ValueConverter<decimal, string>(
            value => value.ToString(CultureInfo.InvariantCulture),
            value => decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture));
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            entity.Property(x => x.CurrentBalance).HasConversion(money).HasColumnType("TEXT");
            entity.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<Goal>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.TargetAmount).HasConversion(money).HasColumnType("TEXT");
            entity.Property(x => x.AccumulatedAmount).HasConversion(money).HasColumnType("TEXT");
            entity.HasOne(x => x.Account).WithMany(x => x.Goals).HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
            entity.Property(x => x.Amount).HasConversion(money).HasColumnType("TEXT");
            entity.Property(x => x.Description).HasMaxLength(250);
            entity.HasOne(x => x.Account).WithMany(x => x.Transactions).HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Goal).WithMany().HasForeignKey(x => x.GoalId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

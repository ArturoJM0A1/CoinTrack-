using System.Globalization;
using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
namespace CoinTrack.Web.Data;

/// <summary>
/// Configuración relacional compartida por la aplicación y los archivos de migración.
/// Mantener un solo punto de definición evita que el esquema real y el snapshot diverjan.
/// </summary>
internal static class MigrationModelBuilder
{
    // SQLite no dispone de un tipo decimal nativo exacto. Convertimos decimal a
    // texto con cultura invariante (punto decimal), y lo recuperamos como decimal.
    // Esto evita almacenar importes mediante REAL, que usa coma flotante binaria.
    private static readonly ValueConverter<decimal, string> MoneyConverter = new(
        value => value.ToString(CultureInfo.InvariantCulture),
        value => decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture));

    internal static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Accounts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property(x => x.Name).HasMaxLength(80).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.Currency).HasMaxLength(3).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.CreatedAt).HasColumnType("TEXT");
            entity.Property(x => x.CurrentBalance).HasConversion(MoneyConverter).HasColumnType("TEXT");
            // Token usado para detectar modificaciones concurrentes del saldo.
            entity.Property(x => x.Version).IsConcurrencyToken().HasColumnType("INTEGER");
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.ToTable("Goals");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.TargetAmount).HasConversion(MoneyConverter).HasColumnType("TEXT");
            entity.Property(x => x.AccumulatedAmount).HasConversion(MoneyConverter).HasColumnType("TEXT");
            entity.Property(x => x.CreatedAt).HasColumnType("TEXT");
            entity.Property(x => x.Deadline).HasColumnType("TEXT");
            entity.Property(x => x.AllowExcess).HasColumnType("INTEGER");
            entity.Property(x => x.AccountId).HasColumnType("TEXT");
            // Índice de clave foránea: acelera la búsqueda de metas por cuenta.
            entity.HasIndex(x => x.AccountId);
            entity.HasOne(x => x.Account).WithMany(x => x.Goals)
                .HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property(x => x.IdempotencyKey).HasColumnType("TEXT");
            entity.Property(x => x.Type).HasColumnType("INTEGER");
            entity.Property(x => x.Amount).HasConversion(MoneyConverter).HasColumnType("TEXT");
            entity.Property(x => x.Date).HasColumnType("TEXT");
            entity.Property(x => x.Description).HasMaxLength(250).IsRequired().HasColumnType("TEXT");
            entity.Property(x => x.AccountId).HasColumnType("TEXT");
            entity.Property(x => x.GoalId).HasColumnType("TEXT");

            // Índices para filtrar movimientos por cuenta y meta. La clave única
            // de idempotencia también actúa como índice para reconocer reintentos.
            entity.HasIndex(x => x.AccountId);
            entity.HasIndex(x => x.GoalId);
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();

            entity.HasOne(x => x.Account).WithMany(x => x.Transactions)
                .HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Goal).WithMany()
                .HasForeignKey(x => x.GoalId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

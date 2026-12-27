using CoinTrack.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CoinTrack.Web.Data.Migrations;

/// <summary>
/// Migración inicial: crea las tablas, claves foráneas e índices de CoinTrack.
/// Las modificaciones futuras deben agregarse mediante nuevas migraciones.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("202612270001_InitialCreate")]
public sealed class InitialCreate : Migration
{
    // Reutiliza la misma definición de modelo que usa AppDbContext en ejecución.
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        MigrationModelBuilder.Configure(modelBuilder);

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Una tabla por entidad. Los importes usan TEXT porque el ValueConverter
        // guarda decimal como texto invariante para conservar todos sus dígitos.
        migrationBuilder.CreateTable("Accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                CurrentBalance = table.Column<string>(type: "TEXT", nullable: false),
                Currency = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Version = table.Column<int>(type: "INTEGER", nullable: false)
            }, constraints: table => table.PrimaryKey("PK_Accounts", x => x.Id));

        migrationBuilder.CreateTable("Goals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                TargetAmount = table.Column<string>(type: "TEXT", nullable: false),
                AccumulatedAmount = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Deadline = table.Column<DateTime>(type: "TEXT", nullable: true),
                AllowExcess = table.Column<bool>(type: "INTEGER", nullable: false),
                AccountId = table.Column<Guid>(type: "TEXT", nullable: false)
            }, constraints: table =>
            {
                table.PrimaryKey("PK_Goals", x => x.Id);
                table.ForeignKey("FK_Goals_Accounts_AccountId", x => x.AccountId, "Accounts", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable("Transactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                IdempotencyKey = table.Column<Guid>(type: "TEXT", nullable: false),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                Amount = table.Column<string>(type: "TEXT", nullable: false),
                Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                AccountId = table.Column<Guid>(type: "TEXT", nullable: false),
                GoalId = table.Column<Guid>(type: "TEXT", nullable: true)
            }, constraints: table =>
            {
                table.PrimaryKey("PK_Transactions", x => x.Id);
                table.ForeignKey("FK_Transactions_Accounts_AccountId", x => x.AccountId, "Accounts", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_Transactions_Goals_GoalId", x => x.GoalId, "Goals", "Id", onDelete: ReferentialAction.Restrict);
            });

        // Índices para consultas por relación e idempotencia.
        migrationBuilder.CreateIndex("IX_Goals_AccountId", "Goals", "AccountId");
        migrationBuilder.CreateIndex("IX_Transactions_AccountId", "Transactions", "AccountId");
        migrationBuilder.CreateIndex("IX_Transactions_GoalId", "Transactions", "GoalId");
        migrationBuilder.CreateIndex("IX_Transactions_IdempotencyKey", "Transactions", "IdempotencyKey", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Down revierte Up en orden inverso para respetar las claves foráneas.
        migrationBuilder.DropTable("Transactions");
        migrationBuilder.DropTable("Goals");
        migrationBuilder.DropTable("Accounts");
    }
}

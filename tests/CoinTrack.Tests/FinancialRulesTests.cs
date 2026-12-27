using CoinTrack.Web.Data;
using CoinTrack.Web.Models;
using CoinTrack.Web.Services;
using CoinTrack.Web.Validators;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoinTrack.Tests;

/// <summary>
/// Pruebas de integración de reglas financieras usando SQLite en memoria.
/// Cada prueba recibe una base aislada y aplica las mismas migraciones que producción.
/// </summary>
public sealed class FinancialRulesTests
{
    private static async Task<(SqliteConnection Connection, AppDbContext Database)> CreateDatabaseAsync()
    {
        // La conexión permanece abierta mientras vive la prueba; SQLite en memoria
        // elimina la base cuando se cierra la conexión.
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var database = new AppDbContext(options);
        await database.Database.MigrateAsync();
        return (connection, database);
    }

    [Fact]
    public async Task DepositAndWithdrawal_UpdateBalanceUsingDecimal()
    {
        var (connection, database) = await CreateDatabaseAsync();
        await using (connection)
        await using (database)
        {
            var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 0m));
            var service = new TransactionService(database);

            // Verifica que los decimales se suman y restan sin pérdida de precisión.
            await service.CreateAsync(new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.Deposit, 1234.55m, "Nómina", null));
            await service.CreateAsync(new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.Withdrawal, 234.05m, "Compra", null));

            Assert.Equal(1000.50m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
        }
    }

    [Fact]
    public async Task WithdrawalAboveBalance_LeavesAccountAndHistoryUnchanged()
    {
        var (connection, database) = await CreateDatabaseAsync();
        await using (connection)
        await using (database)
        {
            var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 80m));
            var service = new TransactionService(database);

            // La operación debe fallar antes de persistir el retiro o cambiar el saldo.
            await Assert.ThrowsAsync<FinancialRuleException>(() =>
                service.CreateAsync(new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.Withdrawal, 80.01m, "", null)));

            Assert.Equal(80m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
            Assert.Single(await database.Transactions.ToListAsync());
        }
    }

    [Fact]
    public async Task GoalContribution_DebitsAccountAndCreditsGoalAtomically()
    {
        var (connection, database) = await CreateDatabaseAsync();
        await using (connection)
        await using (database)
        {
            var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 300m));
            var goal = await new GoalService(database).CreateAsync(new CreateGoalCommand(account.Id, "Laptop", "", 100m, null, false));

            await new TransactionService(database).CreateAsync(
                new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.GoalContribution, 80m, "Ahorro", goal.Id));

            // Comprueba las dos caras de la operación: débito en cuenta y crédito en meta.
            Assert.Equal(220m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
            Assert.Equal(80m, (await database.Goals.SingleAsync(x => x.Id == goal.Id)).AccumulatedAmount);
        }
    }

    [Fact]
    public async Task ContributionAboveRemainingAmount_DoesNotChangeAnything()
    {
        var (connection, database) = await CreateDatabaseAsync();
        await using (connection)
        await using (database)
        {
            var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 300m));
            var goal = await new GoalService(database).CreateAsync(new CreateGoalCommand(account.Id, "Viaje", "", 100m, null, false));
            var service = new TransactionService(database);

            await service.CreateAsync(new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.GoalContribution, 80m, "", goal.Id));

            // La meta solo tiene 20 pendientes; aportar 30 debe dejar intactos
            // tanto el saldo como el acumulado y el historial.
            await Assert.ThrowsAsync<FinancialRuleException>(() =>
                service.CreateAsync(new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.GoalContribution, 30m, "", goal.Id)));

            Assert.Equal(220m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
            Assert.Equal(80m, (await database.Goals.SingleAsync(x => x.Id == goal.Id)).AccumulatedAmount);
            Assert.Equal(2, await database.Transactions.CountAsync());
        }
    }

    [Fact]
    public async Task DuplicateIdempotencyKey_IsRejectedWithoutSecondDebit()
    {
        var (connection, database) = await CreateDatabaseAsync();
        await using (connection)
        await using (database)
        {
            var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 100m));
            var key = Guid.NewGuid();
            var command = new CreateTransactionCommand(key, account.Id, TransactionType.Deposit, 25m, "Depósito", null);
            var service = new TransactionService(database);

            await service.CreateAsync(command);

            // Repetir la misma clave simula un doble clic o un reintento HTTP.
            await Assert.ThrowsAsync<DuplicateOperationException>(() => service.CreateAsync(command));
            Assert.Equal(125m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
            Assert.Equal(2, await database.Transactions.CountAsync());
        }
    }

    [Fact]
    public void Projection_UsesCeilingAndCalculatesCompletionDate()
    {
        var goal = new Goal { TargetAmount = 1350m, AccumulatedAmount = 0m };
        var result = new SavingsProjectionService().Project(goal, 500m, new DateTime(2026, 1, 31));

        Assert.True(result.CanCalculate);
        Assert.Equal(3, result.MonthsEstimated);
        Assert.Equal(new DateTime(2026, 4, 30), result.EstimatedCompletionDate);
    }

    [Fact]
    public void CompletedGoal_RequiresZeroMonthsEvenWithoutMonthlyContribution()
    {
        var goal = new Goal { TargetAmount = 100m, AccumulatedAmount = 100m };
        var result = new SavingsProjectionService().Project(goal, 0m, new DateTime(2026, 3, 1));

        Assert.True(result.CanCalculate);
        Assert.Equal(0, result.MonthsEstimated);
        Assert.Equal(new DateTime(2026, 3, 1), result.EstimatedCompletionDate);
    }

    [Fact]
    public void PendingGoalWithZeroMonthlyContribution_CannotBeProjected()
    {
        var goal = new Goal { TargetAmount = 100m, AccumulatedAmount = 20m };
        var result = new SavingsProjectionService().Project(goal, 0m);

        Assert.False(result.CanCalculate);
        Assert.Null(result.MonthsEstimated);
        Assert.Equal(80m, result.RemainingAmount);
    }

    [Fact]
    public void GoalProgressAndRemainingAmount_AreCalculatedFromDecimalValues()
    {
        var goal = new Goal { TargetAmount = 250m, AccumulatedAmount = 62.5m };

        Assert.Equal(25m, goal.ProgressPercentage);
        Assert.Equal(187.5m, goal.RemainingAmount);
        Assert.Equal("En progreso", goal.Status);
    }
}

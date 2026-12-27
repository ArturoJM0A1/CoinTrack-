using CoinTrack.Web.Data;
using CoinTrack.Web.Models;
using CoinTrack.Web.Services;
using CoinTrack.Web.Validators;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoinTrack.Tests;

/// <summary>Pruebas de reglas complementarias de metas y monedas.</summary>
public sealed class GoalAndCurrencyTests
{
    [Fact]
    public void NonPositiveGoalTarget_IsRejected()
    {
        var exception = Assert.Throws<FinancialRuleException>(() =>
            FinancialValidator.EnsureGoalTarget(0m));

        Assert.Contains("mayor que cero", exception.Message);
    }

    [Fact]
    public async Task AccountCannotMixCurrenciesInGlobalBalance()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var database = new AppDbContext(options);
        await database.Database.MigrateAsync();

        var service = new AccountService(database);
        await service.CreateAsync(new CreateAccountCommand("Cuenta MX", "MXN", 0m));

        // No se suman saldos de monedas distintas mientras no exista una regla
        // de conversión con tipo de cambio y fecha definidos.
        await Assert.ThrowsAsync<FinancialRuleException>(() =>
            service.CreateAsync(new CreateAccountCommand("Cuenta USD", "USD", 0m)));

        Assert.Single(await database.Accounts.ToListAsync());
    }

    [Fact]
    public async Task GoalWithAllowExcess_CanReceiveMoreThanTarget()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var database = new AppDbContext(options);
        await database.Database.MigrateAsync();

        var account = await new AccountService(database).CreateAsync(new CreateAccountCommand("Principal", "MXN", 100m));
        var goal = await new GoalService(database).CreateAsync(new CreateGoalCommand(account.Id, "Fondo", "", 50m, null, true));

        await new TransactionService(database).CreateAsync(
            new CreateTransactionCommand(Guid.NewGuid(), account.Id, TransactionType.GoalContribution, 65m, "", goal.Id));

        var savedGoal = await database.Goals.SingleAsync(x => x.Id == goal.Id);
        Assert.Equal(65m, savedGoal.AccumulatedAmount);
        Assert.Equal(130m, savedGoal.ProgressPercentage);
        Assert.Equal("Completada", savedGoal.Status);
        Assert.Equal(35m, (await database.Accounts.SingleAsync(x => x.Id == account.Id)).CurrentBalance);
    }
}

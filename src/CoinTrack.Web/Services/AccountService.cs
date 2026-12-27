using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Services;

/// <summary>Contiene las reglas de creación y consulta de cuentas.</summary>
public sealed class AccountService(AppDbContext database) : IAccountService
{
    public async Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken cancellationToken = default) =>
        // AsNoTracking es apropiado para consultas de solo lectura: EF Core no necesita
        // detectar cambios en estas instancias.
        await database.Accounts.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<Account> CreateAsync(CreateAccountCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length > 80)
            throw new FinancialRuleException("El nombre de la cuenta debe tener entre 1 y 80 caracteres.");
        FinancialValidator.EnsureCurrency(command.Currency);
        FinancialValidator.EnsureNonNegativeAmount(command.InitialBalance, "El saldo inicial");

        var currency = command.Currency.Trim().ToUpperInvariant();

        // El resumen suma cuentas. Mientras no exista conversión de divisas, todas
        // las cuentas deben tener la misma moneda para no combinar importes distintos.
        var existingCurrency = await database.Accounts.Select(x => x.Currency).FirstOrDefaultAsync(cancellationToken);
        if (existingCurrency is not null && !string.Equals(existingCurrency, currency, StringComparison.OrdinalIgnoreCase))
            throw new FinancialRuleException($"CoinTrack usa una moneda base por instalación ({existingCurrency}). No se pueden sumar cuentas con monedas diferentes sin conversión cambiaria.");

        // La cuenta y su posible depósito inicial se guardan juntos. Si falla la
        // inserción del movimiento, tampoco debe quedar una cuenta a medio crear.
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        var account = new Account
        {
            Name = command.Name.Trim(), Currency = currency,
            CurrentBalance = command.InitialBalance, CreatedAt = DateTime.UtcNow
        };
        database.Accounts.Add(account);

        if (command.InitialBalance > 0m)
        {
            database.Transactions.Add(new Transaction
            {
                IdempotencyKey = Guid.NewGuid(), AccountId = account.Id, Type = TransactionType.Deposit,
                Amount = command.InitialBalance, Description = "Saldo inicial", Date = DateTime.UtcNow
            });
        }

        await database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return account;
    }
}

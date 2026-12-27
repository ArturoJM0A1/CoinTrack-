using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Services;
public sealed class AccountService(AppDbContext database) : IAccountService
{
    public async Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await database.Accounts.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<Account> CreateAsync(CreateAccountCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length > 80)
            throw new FinancialRuleException("El nombre de la cuenta debe tener entre 1 y 80 caracteres.");
        FinancialValidator.EnsureCurrency(command.Currency);
        FinancialValidator.EnsureNonNegativeAmount(command.InitialBalance, "El saldo inicial");

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        var account = new Account
        {
            Name = command.Name.Trim(), Currency = command.Currency.Trim().ToUpperInvariant(),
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

using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Services;
public sealed class TransactionService(AppDbContext database) : ITransactionService
{
    public async Task<IReadOnlyList<Transaction>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default) =>
        await database.Transactions.AsNoTracking().Include(x => x.Account).Include(x => x.Goal)
            .OrderByDescending(x => x.Date).Take(Math.Clamp(limit, 1, 500)).ToListAsync(cancellationToken);

    public async Task<Transaction> CreateAsync(CreateTransactionCommand command, CancellationToken cancellationToken = default)
    {
        FinancialValidator.EnsurePositiveAmount(command.Amount);
        if (command.IdempotencyKey == Guid.Empty) throw new FinancialRuleException("La clave de operación no es válida.");
        if (!Enum.IsDefined(command.Type)) throw new FinancialRuleException("El tipo de movimiento no es válido.");
        if ((command.Description ?? string.Empty).Length > 250) throw new FinancialRuleException("La descripción no puede superar 250 caracteres.");

        await using var dbTransaction = await database.Database.BeginTransactionAsync(cancellationToken);
        if (await database.Transactions.AnyAsync(x => x.IdempotencyKey == command.IdempotencyKey, cancellationToken))
            throw new DuplicateOperationException("Este movimiento ya fue registrado. No se aplicó por segunda vez.");

        var account = await database.Accounts.SingleOrDefaultAsync(x => x.Id == command.AccountId, cancellationToken)
            ?? throw new FinancialRuleException("La cuenta seleccionada no existe.");
        Goal? goal = null;

        switch (command.Type)
        {
            case TransactionType.Deposit:
                if (command.GoalId is not null) throw new FinancialRuleException("Un depósito no debe referenciar una meta.");
                account.CurrentBalance += command.Amount;
                break;
            case TransactionType.Withdrawal:
                if (command.GoalId is not null) throw new FinancialRuleException("Un retiro no debe referenciar una meta.");
                if (command.Amount > account.CurrentBalance) throw new FinancialRuleException("Saldo insuficiente para realizar el retiro.");
                account.CurrentBalance -= command.Amount;
                break;
            case TransactionType.GoalContribution:
                if (command.GoalId is null) throw new FinancialRuleException("Selecciona la meta que recibirá la aportación.");
                if (command.Amount > account.CurrentBalance) throw new FinancialRuleException("Saldo insuficiente para realizar la aportación.");
                goal = await database.Goals.SingleOrDefaultAsync(
                    x => x.Id == command.GoalId.Value && x.AccountId == account.Id, cancellationToken);
                if (goal is null) throw new FinancialRuleException("La meta no existe o pertenece a otra cuenta.");
                if (!goal.AllowExcess && command.Amount > goal.RemainingAmount)
                    throw new FinancialRuleException("La aportación supera el dinero pendiente de la meta. Habilita excedentes para permitirlo.");
                account.CurrentBalance -= command.Amount;
                goal.AccumulatedAmount += command.Amount;
                break;
            default:
                throw new FinancialRuleException("El tipo de movimiento no está soportado.");
        }

        account.Version++;
        var item = new Transaction
        {
            IdempotencyKey = command.IdempotencyKey, AccountId = account.Id, GoalId = goal?.Id,
            Type = command.Type, Amount = command.Amount,
            Description = string.IsNullOrWhiteSpace(command.Description) ? DefaultDescription(command.Type, goal) : command.Description.Trim(),
            Date = DateTime.UtcNow
        };
        database.Transactions.Add(item);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw new FinancialRuleException("La cuenta cambió durante la operación. Actualiza los datos e inténtalo nuevamente.");
        }
        catch (DbUpdateException exception) when (exception.ToString().Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw new DuplicateOperationException("Este movimiento ya fue registrado. No se aplicó por segunda vez.");
        }
        return item;
    }

    private static string DefaultDescription(TransactionType type, Goal? goal) => type switch
    {
        TransactionType.Deposit => "Depósito",
        TransactionType.Withdrawal => "Retiro",
        TransactionType.GoalContribution => $"Aportación a {goal?.Name ?? "meta"}",
        _ => "Movimiento"
    };
}

using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Services;

/// <summary>Consolida indicadores que la pantalla de inicio muestra juntos.</summary>
public sealed class SummaryService(AppDbContext database) : ISummaryService
{
    public async Task<FinancialSummary> GetAsync(CancellationToken cancellationToken = default)
    {
        // Se cargan los conjuntos como solo lectura. Los importes agregados se
        // calculan en C# con decimal para conservar el tipo monetario.
        var accounts = await database.Accounts.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);
        var transactions = await database.Transactions.AsNoTracking().ToListAsync(cancellationToken);
        var goals = await database.Goals.AsNoTracking().Include(x => x.Account).OrderBy(x => x.CreatedAt).ToListAsync(cancellationToken);

        var target = goals.Sum(x => x.TargetAmount);
        var saved = goals.Sum(x => x.AccumulatedAmount);

        // Si todavía no hay metas, el porcentaje se define como cero para evitar
        // dividir entre cero.
        var progress = target == 0m ? 0m : saved / target * 100m;

        var goalSummaries = goals.Select(x => new GoalSummary(
            x.Id, x.Name, x.TargetAmount, x.AccumulatedAmount, x.RemainingAmount,
            x.ProgressPercentage, x.Status, x.Account.Currency)).ToList();

        return new FinancialSummary(
            accounts.Sum(x => x.CurrentBalance),
            transactions.Where(x => x.Type == TransactionType.Deposit).Sum(x => x.Amount),
            transactions.Where(x => x.Type == TransactionType.Withdrawal).Sum(x => x.Amount),
            saved,
            goals.Count(x => x.AccumulatedAmount < x.TargetAmount),
            progress,
            accounts,
            goalSummaries);
    }
}

namespace CoinTrack.Web.Models;

// DTOs de lectura: contienen los datos listos para presentar sin exponer
// directamente consultas de EF Core a las vistas.
public sealed record GoalSummary(
    Guid Id,
    string Name,
    decimal TargetAmount,
    decimal AccumulatedAmount,
    decimal RemainingAmount,
    decimal ProgressPercentage,
    string Status,
    string Currency);

public sealed record FinancialSummary(
    decimal AvailableBalance,
    decimal TotalDeposited,
    decimal TotalWithdrawn,
    decimal SavedInGoals,
    int ActiveGoals,
    decimal OverallProgressPercentage,
    IReadOnlyList<Account> Accounts,
    IReadOnlyList<GoalSummary> Goals);

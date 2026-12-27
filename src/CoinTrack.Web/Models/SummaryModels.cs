namespace CoinTrack.Web.Models;
public sealed record GoalSummary(Guid Id, string Name, decimal TargetAmount, decimal AccumulatedAmount,
    decimal RemainingAmount, decimal ProgressPercentage, string Status, string Currency);
public sealed record FinancialSummary(decimal AvailableBalance, decimal TotalDeposited, decimal TotalWithdrawn,
    decimal SavedInGoals, int ActiveGoals, decimal OverallProgressPercentage,
    IReadOnlyList<Account> Accounts, IReadOnlyList<GoalSummary> Goals);

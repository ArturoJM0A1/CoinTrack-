namespace CoinTrack.Web.Models;
public sealed record ProjectionResult(bool CanCalculate, int? MonthsEstimated,
    DateTime? EstimatedCompletionDate, decimal RemainingAmount, string? Message);

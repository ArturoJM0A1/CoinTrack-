namespace CoinTrack.Web.Models;

/// <summary>
/// Resultado de una proyección. CanCalculate distingue un cálculo válido de
/// un caso donde no existe un aporte mensual positivo.
/// </summary>
public sealed record ProjectionResult(
    bool CanCalculate,
    int? MonthsEstimated,
    DateTime? EstimatedCompletionDate,
    decimal RemainingAmount,
    string? Message);

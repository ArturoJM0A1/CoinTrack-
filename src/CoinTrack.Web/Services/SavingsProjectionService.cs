using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
namespace CoinTrack.Web.Services;

/// <summary>Calcula cuánto tiempo falta para alcanzar una meta con aportes fijos.</summary>
public sealed class SavingsProjectionService : ISavingsProjectionService
{
    public ProjectionResult Project(Goal goal, decimal monthlyContribution, DateTime? referenceDate = null)
    {
        // La fecha se inyecta opcionalmente para que las pruebas sean deterministas.
        var today = (referenceDate ?? DateTime.Today).Date;
        var remaining = goal.RemainingAmount;

        if (remaining <= 0m)
            return new ProjectionResult(true, 0, today, 0m, "La meta ya está completada.");

        if (monthlyContribution <= 0m)
            return new ProjectionResult(false, null, null, remaining,
                "Indica un aporte mensual mayor que cero para calcular la proyección.");

        // Ceiling redondea hacia arriba: una fracción de mes requiere otro mes entero.
        var monthsValue = Math.Ceiling(remaining / monthlyContribution);

        // DateTime.AddMonths acepta un rango limitado. Se responde con un resultado
        // controlado en vez de dejar que una fecha fuera de rango lance una excepción.
        if (monthsValue > 120_000m)
            return new ProjectionResult(false, null, null, remaining,
                "El plazo supera el rango de fechas que puede representarse.");

        var months = decimal.ToInt32(monthsValue);
        return new ProjectionResult(true, months, today.AddMonths(months), remaining,
            $"Con ese aporte mensual, completarás la meta en {months} mes(es).");
    }
}

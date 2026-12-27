namespace CoinTrack.Web.Models;

/// <summary>
/// Objetivo de ahorro asociado a una cuenta. Los importes de objetivo y acumulado
/// forman la base de los cálculos de progreso.
/// </summary>
public sealed class Goal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal AccumulatedAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? Deadline { get; set; }
    public bool AllowExcess { get; set; }
    public Guid AccountId { get; set; }

    // Referencia de navegación hacia la cuenta propietaria de la meta.
    public Account Account { get; set; } = null!;

    // Las expresiones calculadas no se guardan como columnas: se derivan siempre
    // de los importes actuales para evitar mantener datos duplicados.
    public decimal ProgressPercentage =>
        TargetAmount <= 0m ? 0m : AccumulatedAmount / TargetAmount * 100m;

    // Math.Max evita mostrar un faltante negativo cuando la meta permite excedentes.
    public decimal RemainingAmount => Math.Max(0m, TargetAmount - AccumulatedAmount);

    // Estado de lectura para la interfaz; no modifica el estado financiero.
    public string Status =>
        AccumulatedAmount >= TargetAmount ? "Completada" :
        AccumulatedAmount > 0m ? "En progreso" : "Pendiente";
}

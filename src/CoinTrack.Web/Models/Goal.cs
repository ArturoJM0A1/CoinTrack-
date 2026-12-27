namespace CoinTrack.Web.Models;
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
    public Account Account { get; set; } = null!;
    public decimal ProgressPercentage => TargetAmount <= 0m ? 0m : AccumulatedAmount / TargetAmount * 100m;
    public decimal RemainingAmount => Math.Max(0m, TargetAmount - AccumulatedAmount);
    public string Status => AccumulatedAmount >= TargetAmount ? "Completada" : AccumulatedAmount > 0m ? "En progreso" : "Pendiente";
}

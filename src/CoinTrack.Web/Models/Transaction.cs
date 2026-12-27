namespace CoinTrack.Web.Models;
public sealed class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid IdempotencyKey { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public Guid AccountId { get; set; }
    public Guid? GoalId { get; set; }
    public Account Account { get; set; } = null!;
    public Goal? Goal { get; set; }
}

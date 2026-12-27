namespace CoinTrack.Web.Models;
public sealed class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Version { get; set; }
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

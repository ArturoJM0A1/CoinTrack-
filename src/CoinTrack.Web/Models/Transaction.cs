namespace CoinTrack.Web.Models;

/// <summary>
/// Registro histórico de un movimiento. Las transacciones se conservan para
/// poder auditar cómo cambió el saldo y qué meta recibió una aportación.
/// </summary>
public sealed class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Clave única suministrada por el formulario. Si el navegador reenvía una
    // petición, el índice único evita aplicar el mismo movimiento dos veces.
    public Guid IdempotencyKey { get; set; }

    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public Guid AccountId { get; set; }

    // Solo las aportaciones a metas tienen GoalId; en depósitos y retiros es null.
    public Guid? GoalId { get; set; }

    public Account Account { get; set; } = null!;
    public Goal? Goal { get; set; }
}

namespace CoinTrack.Web.Models;

// Los Commands describen operaciones que los servicios deben ejecutar.
// Separan los datos de entrada de las entidades que EF Core persiste.
public sealed record CreateAccountCommand(string Name, string Currency, decimal InitialBalance);

public sealed record CreateGoalCommand(
    Guid AccountId,
    string Name,
    string Description,
    decimal TargetAmount,
    DateTime? Deadline,
    bool AllowExcess);

public sealed record CreateTransactionCommand(
    Guid IdempotencyKey,
    Guid AccountId,
    TransactionType Type,
    decimal Amount,
    string Description,
    Guid? GoalId);

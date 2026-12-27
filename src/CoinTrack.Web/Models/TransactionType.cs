namespace CoinTrack.Web.Models;

/// <summary>Tipos de operación que puede registrar el historial financiero.</summary>
public enum TransactionType
{
    Deposit = 1,
    Withdrawal = 2,
    GoalContribution = 3
}

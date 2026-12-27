using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;

/// <summary>
/// Contrato del historial y del registro de movimientos. La lógica de saldo
/// permanece en el servicio, no en el controlador ni en la vista.
/// </summary>
public interface ITransactionService
{
    Task<IReadOnlyList<Transaction>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default);
    Task<Transaction> CreateAsync(CreateTransactionCommand command, CancellationToken cancellationToken = default);
}

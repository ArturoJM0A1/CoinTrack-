using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;
public interface ITransactionService
{
    Task<IReadOnlyList<Transaction>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default);
    Task<Transaction> CreateAsync(CreateTransactionCommand command, CancellationToken cancellationToken = default);
}

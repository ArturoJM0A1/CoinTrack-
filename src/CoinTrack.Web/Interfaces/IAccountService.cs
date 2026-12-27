using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;
public interface IAccountService
{
    Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Account> CreateAsync(CreateAccountCommand command, CancellationToken cancellationToken = default);
}

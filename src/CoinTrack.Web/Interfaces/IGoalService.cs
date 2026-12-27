using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;
public interface IGoalService
{
    Task<IReadOnlyList<Goal>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Goal> CreateAsync(CreateGoalCommand command, CancellationToken cancellationToken = default);
}

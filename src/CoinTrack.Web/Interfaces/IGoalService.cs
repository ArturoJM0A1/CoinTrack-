using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;

/// <summary>Contrato para consultar y crear metas de ahorro.</summary>
public interface IGoalService
{
    Task<IReadOnlyList<Goal>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Goal> CreateAsync(CreateGoalCommand command, CancellationToken cancellationToken = default);
}

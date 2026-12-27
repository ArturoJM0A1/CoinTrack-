using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;
public interface ISavingsProjectionService
{
    ProjectionResult Project(Goal goal, decimal monthlyContribution, DateTime? referenceDate = null);
}

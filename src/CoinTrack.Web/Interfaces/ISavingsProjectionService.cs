using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;

/// <summary>
/// Calcula meses y fecha estimada sin guardar cambios en la base de datos.
/// </summary>
public interface ISavingsProjectionService
{
    ProjectionResult Project(Goal goal, decimal monthlyContribution, DateTime? referenceDate = null);
}

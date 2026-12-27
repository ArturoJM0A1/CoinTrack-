using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;

/// <summary>Proporciona una lectura consolidada de los indicadores financieros.</summary>
public interface ISummaryService
{
    Task<FinancialSummary> GetAsync(CancellationToken cancellationToken = default);
}

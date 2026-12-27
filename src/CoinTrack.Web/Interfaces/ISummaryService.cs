using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;
public interface ISummaryService { Task<FinancialSummary> GetAsync(CancellationToken cancellationToken = default); }

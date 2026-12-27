using CoinTrack.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;
public sealed class HomeController(ISummaryService summaryService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await summaryService.GetAsync(cancellationToken));
    public IActionResult Error() => View();
}

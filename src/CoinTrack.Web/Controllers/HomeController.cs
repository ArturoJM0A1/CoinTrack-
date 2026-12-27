using CoinTrack.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;

/// <summary>Entrega los datos de resumen a la pantalla principal.</summary>
public sealed class HomeController(ISummaryService summaryService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        // El controlador coordina la petición; los cálculos viven en SummaryService.
        View(await summaryService.GetAsync(cancellationToken));

    public IActionResult Error() => View();
}

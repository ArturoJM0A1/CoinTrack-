using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;

/// <summary>Coordina el formulario y el cálculo de proyecciones de ahorro.</summary>
public sealed class ProjectionsController(
    IGoalService goalService,
    ISavingsProjectionService projectionService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var goals = await goalService.GetAllAsync(cancellationToken);
        return View(new ProjectionPageModel(goals, new ProjectionInputModel(), null, null));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(ProjectionInputModel input, CancellationToken cancellationToken)
    {
        var goals = await goalService.GetAllAsync(cancellationToken);

        if (!ModelState.IsValid)
            return View("Index", new ProjectionPageModel(goals, input, null, goals.FirstOrDefault(x => x.Id == input.GoalId)));

        var goal = goals.FirstOrDefault(x => x.Id == input.GoalId);
        if (goal is null)
        {
            ModelState.AddModelError(nameof(input.GoalId), "Selecciona una meta válida.");
            return View("Index", new ProjectionPageModel(goals, input, null, null));
        }

        // La proyección es un cálculo de solo lectura: no crea movimientos ni
        // modifica el monto acumulado de la meta.
        var result = projectionService.Project(goal, input.MonthlyContribution);
        return View("Index", new ProjectionPageModel(goals, input, result, goal));
    }
}

using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;

/// <summary>Gestiona la consulta y creación de metas de ahorro.</summary>
public sealed class GoalsController(IGoalService goalService, IAccountService accountService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await goalService.GetAllAsync(cancellationToken));

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var accounts = await accountService.GetAllAsync(cancellationToken);

        // Una meta siempre pertenece a una cuenta. Si todavía no hay cuentas,
        // el flujo guía al usuario para crear primero una.
        if (accounts.Count == 0) return RedirectToAction("Create", "Accounts");

        ViewBag.Accounts = accounts;
        return View(new GoalCreateModel { AccountId = accounts[0].Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoalCreateModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadAccountsAsync(cancellationToken);
            return View(model);
        }

        try
        {
            await goalService.CreateAsync(new CreateGoalCommand(model.AccountId, model.Name, model.Description,
                model.TargetAmount, model.Deadline, model.AllowExcess));
            TempData["Success"] = "La meta se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (FinancialRuleException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadAccountsAsync(cancellationToken);
            return View(model);
        }
    }

    // Repone las opciones del selector cuando el formulario debe volver a mostrarse.
    private async Task LoadAccountsAsync(CancellationToken cancellationToken) =>
        ViewBag.Accounts = await accountService.GetAllAsync(cancellationToken);
}

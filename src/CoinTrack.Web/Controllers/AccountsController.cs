using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;

/// <summary>Endpoints MVC para listar y registrar cuentas.</summary>
public sealed class AccountsController(IAccountService accountService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await accountService.GetAllAsync(cancellationToken));

    [HttpGet]
    public IActionResult Create() => View(new AccountCreateModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountCreateModel model, CancellationToken cancellationToken)
    {
        // Primero se valida el modelo web. Después se transforma en un Command
        // y se delega la regla financiera al servicio.
        if (!ModelState.IsValid) return View(model);

        try
        {
            await accountService.CreateAsync(new CreateAccountCommand(model.Name, model.Currency, model.InitialBalance), cancellationToken);
            TempData["Success"] = "La cuenta se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (FinancialRuleException exception)
        {
            // Las reglas del dominio se muestran como errores del formulario.
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }
}

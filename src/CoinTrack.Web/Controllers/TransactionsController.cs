using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;

/// <summary>Lista el historial y recibe peticiones para registrar movimientos.</summary>
public sealed class TransactionsController(
    ITransactionService transactionService,
    IAccountService accountService,
    IGoalService goalService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await transactionService.GetRecentAsync(200, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var accounts = await accountService.GetAllAsync(cancellationToken);
        if (accounts.Count == 0) return RedirectToAction("Create", "Accounts");

        await LoadSelectionsAsync(cancellationToken);
        return View(new TransactionCreateModel { AccountId = accounts[0].Id, IdempotencyKey = Guid.NewGuid() });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionCreateModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(cancellationToken);
            return View(model);
        }

        try
        {
            // El controlador convierte el formulario en un comando. TransactionService
            // se ocupa de validar saldos y guardar el movimiento de forma atómica.
            await transactionService.CreateAsync(new CreateTransactionCommand(model.IdempotencyKey, model.AccountId,
                model.Type, model.Amount, model.Description, model.GoalId), cancellationToken);
            TempData["Success"] = "El movimiento se registró correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (FinancialRuleException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadSelectionsAsync(cancellationToken);
            return View(model);
        }
        catch (DuplicateOperationException exception)
        {
            // Al detectar un reintento duplicado, se muestra el error y se prepara
            // una nueva clave para que el siguiente envío sea una operación distinta.
            ModelState.AddModelError(string.Empty, exception.Message);
            model.IdempotencyKey = Guid.NewGuid();
            await LoadSelectionsAsync(cancellationToken);
            return View(model);
        }
    }

    // Los selectores se cargan de nuevo cuando hay errores para que la vista
    // conserve sus opciones al volver a mostrar el formulario.
    private async Task LoadSelectionsAsync(CancellationToken cancellationToken)
    {
        ViewBag.Accounts = await accountService.GetAllAsync(cancellationToken);
        ViewBag.Goals = await goalService.GetAllAsync(cancellationToken);
    }
}

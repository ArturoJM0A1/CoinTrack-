using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.AspNetCore.Mvc;
namespace CoinTrack.Web.Controllers;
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
            ModelState.AddModelError(string.Empty, exception.Message);
            model.IdempotencyKey = Guid.NewGuid();
            await LoadSelectionsAsync(cancellationToken);
            return View(model);
        }
    }

    private async Task LoadSelectionsAsync(CancellationToken cancellationToken)
    {
        ViewBag.Accounts = await accountService.GetAllAsync(cancellationToken);
        ViewBag.Goals = await goalService.GetAllAsync(cancellationToken);
    }
}

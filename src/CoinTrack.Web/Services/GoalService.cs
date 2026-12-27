using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Models;
using CoinTrack.Web.Validators;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Services;

/// <summary>Valida y crea metas vinculadas a una cuenta existente.</summary>
public sealed class GoalService(AppDbContext database) : IGoalService
{
    public async Task<IReadOnlyList<Goal>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await database.Goals.AsNoTracking().Include(x => x.Account).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<Goal> CreateAsync(CreateGoalCommand command, CancellationToken cancellationToken = default)
    {
        FinancialValidator.EnsureGoalTarget(command.TargetAmount);

        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Trim().Length > 100)
            throw new FinancialRuleException("El nombre de la meta es obligatorio y no puede superar 100 caracteres.");
        if ((command.Description ?? string.Empty).Length > 500)
            throw new FinancialRuleException("La descripción no puede superar 500 caracteres.");
        if (!await database.Accounts.AnyAsync(x => x.Id == command.AccountId, cancellationToken))
            throw new FinancialRuleException("La cuenta seleccionada no existe.");

        var goal = new Goal
        {
            AccountId = command.AccountId,
            Name = command.Name.Trim(),
            Description = (command.Description ?? string.Empty).Trim(),
            TargetAmount = command.TargetAmount,
            AccumulatedAmount = 0m,
            Deadline = command.Deadline?.Date,
            AllowExcess = command.AllowExcess,
            CreatedAt = DateTime.UtcNow
        };

        database.Goals.Add(goal);
        await database.SaveChangesAsync(cancellationToken);
        return goal;
    }
}

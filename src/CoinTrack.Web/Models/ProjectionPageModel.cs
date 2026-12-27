namespace CoinTrack.Web.Models;
public sealed record ProjectionPageModel(
    IReadOnlyList<Goal> Goals,
    ProjectionInputModel Input,
    ProjectionResult? Result,
    Goal? SelectedGoal);

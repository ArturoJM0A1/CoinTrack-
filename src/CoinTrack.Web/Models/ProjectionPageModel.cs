namespace CoinTrack.Web.Models;

// Modelo compuesto que la vista de proyecciones necesita para volver a mostrar
// el selector, conservar la entrada del usuario y presentar el resultado.
public sealed record ProjectionPageModel(
    IReadOnlyList<Goal> Goals,
    ProjectionInputModel Input,
    ProjectionResult? Result,
    Goal? SelectedGoal);

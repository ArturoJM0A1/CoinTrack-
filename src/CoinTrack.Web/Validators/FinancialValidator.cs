namespace CoinTrack.Web.Validators;
public static class FinancialValidator
{
    public static void EnsurePositiveAmount(decimal amount)
    {
        if (amount <= 0m) throw new FinancialRuleException("La cantidad debe ser mayor que cero.");
    }
    public static void EnsureNonNegativeAmount(decimal amount, string fieldName)
    {
        if (amount < 0m) throw new FinancialRuleException($"{fieldName} no puede ser negativo.");
    }
    public static void EnsureGoalTarget(decimal target)
    {
        if (target <= 0m) throw new FinancialRuleException("El monto objetivo debe ser mayor que cero.");
    }
    public static void EnsureCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3 ||
            currency.Trim().Any(character => !char.IsAsciiLetter(character)))
            throw new FinancialRuleException("La moneda debe ser un código de tres letras, por ejemplo MXN.");
    }
}
public sealed class FinancialRuleException(string message) : Exception(message) { }
public sealed class DuplicateOperationException(string message) : Exception(message) { }

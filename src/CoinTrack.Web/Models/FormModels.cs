using System.ComponentModel.DataAnnotations;
namespace CoinTrack.Web.Models;
public sealed class AccountCreateModel
{
    [Required, StringLength(80, MinimumLength = 1)] public string Name { get; set; } = "Mi cuenta";
    [Required, StringLength(3, MinimumLength = 3)]
    [RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Usa un código de moneda de tres letras, por ejemplo MXN.")]
    public string Currency { get; set; } = "MXN";
    [Range(typeof(decimal), "0", "79228162514264337593543950335")] public decimal InitialBalance { get; set; }
}
public sealed class GoalCreateModel
{
    [Required] public Guid AccountId { get; set; }
    [Required, StringLength(100, MinimumLength = 1)] public string Name { get; set; } = string.Empty;
    [StringLength(500)] public string Description { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")] public decimal TargetAmount { get; set; }
    [DataType(DataType.Date)] public DateTime? Deadline { get; set; }
    public bool AllowExcess { get; set; }
}
public sealed class TransactionCreateModel
{
    [Required] public Guid AccountId { get; set; }
    [EnumDataType(typeof(TransactionType))] public TransactionType Type { get; set; } = TransactionType.Deposit;
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")] public decimal Amount { get; set; }
    [StringLength(250)] public string Description { get; set; } = string.Empty;
    public Guid? GoalId { get; set; }
    [Required] public Guid IdempotencyKey { get; set; } = Guid.NewGuid();
}
public sealed class ProjectionInputModel
{
    [Required] public Guid GoalId { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")] public decimal MonthlyContribution { get; set; }
}

namespace CoinTrack.Web.Models;

/// <summary>
/// Representa una cuenta financiera. El saldo se almacena como decimal para
/// mantener precisión en operaciones monetarias.
/// </summary>
public sealed class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    // No sustituir decimal por float o double: esos tipos representan números
    // binarios aproximados y pueden introducir diferencias en importes.
    public decimal CurrentBalance { get; set; }

    public string Currency { get; set; } = "MXN";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // EF Core utiliza Version como token optimista de concurrencia. El servicio
    // incrementa este valor cuando modifica el saldo para detectar escrituras simultáneas.
    public int Version { get; set; }

    // Propiedades de navegación: permiten recorrer las relaciones definidas en EF Core.
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

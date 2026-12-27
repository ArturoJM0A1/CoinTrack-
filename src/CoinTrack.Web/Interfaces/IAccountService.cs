using CoinTrack.Web.Models;
namespace CoinTrack.Web.Interfaces;

/// <summary>
/// Contrato de operaciones para crear y consultar cuentas.
/// El controlador depende de esta interfaz y no conoce la clase concreta.
/// </summary>
public interface IAccountService
{
    Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Account> CreateAsync(CreateAccountCommand command, CancellationToken cancellationToken = default);
}

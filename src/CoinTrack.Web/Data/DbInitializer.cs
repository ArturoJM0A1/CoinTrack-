using CoinTrack.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Data;
public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext database, CancellationToken cancellationToken = default)
    {
        await database.Database.MigrateAsync(cancellationToken);
        if (!await database.Accounts.AnyAsync(cancellationToken))
        {
            database.Accounts.Add(new Account { Name = "Mi cuenta principal", Currency = "MXN", CurrentBalance = 0m });
            await database.SaveChangesAsync(cancellationToken);
        }
    }
}

using Microsoft.EntityFrameworkCore;
namespace CoinTrack.Web.Data;
public static class DbInitializer
{
    public static Task InitializeAsync(AppDbContext database, CancellationToken cancellationToken = default) =>
        database.Database.MigrateAsync(cancellationToken);
}

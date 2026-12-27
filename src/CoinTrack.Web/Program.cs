using CoinTrack.Web.Data;
using CoinTrack.Web.Interfaces;
using CoinTrack.Web.Services;
using Microsoft.EntityFrameworkCore;

// Punto de entrada y composición de la aplicación: aquí se registran las dependencias,
// se configura SQLite y se construye el pipeline HTTP de ASP.NET Core.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DbContext se crea por petición/alcance. EF Core administra su ciclo de vida
// y la cadena de conexión vive en appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CoinTrack")));

// Inyección de dependencias: los controladores dependen de interfaces, no de
// implementaciones concretas. Scoped comparte el servicio durante una petición HTTP.
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IGoalService, GoalService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ISummaryService, SummaryService>();
builder.Services.AddScoped<ISavingsProjectionService, SavingsProjectionService>();

var app = builder.Build();

// Las migraciones actualizan el esquema de forma incremental sin borrar los datos.
// El alcance explícito garantiza que el DbContext se libere al terminar la inicialización.
await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.InitializeAsync(database);
}

// Middleware: cada componente procesa la petición HTTP en el orden declarado.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

await app.RunAsync();

// Permite que las pruebas de integración puedan localizar el punto de entrada del host.
public partial class Program { }

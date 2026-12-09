using System.Globalization;
using InventorySystem.Application;
using InventorySystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Configure a conexão DefaultConnection.");
builder.Services.AddInfrastructure(connectionString).AddApplication();
builder.Services.AddControllersWithViews();

var app = builder.Build();
var cultura = new CultureInfo("pt-BR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Setores}/{action=Index}/{id?}");
app.Run();

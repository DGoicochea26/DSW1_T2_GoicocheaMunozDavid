using System.Globalization;
using DSW1_T2_GoicocheaMunozDavid.Interfaces;
using DSW1_T2_GoicocheaMunozDavid.Repositories;
using DSW1_T2_GoicocheaMunozDavid.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();

var app = builder.Build();

var culturaInvariante = CultureInfo.InvariantCulture;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaInvariante),
    SupportedCultures = new List<CultureInfo> { culturaInvariante },
    SupportedUICultures = new List<CultureInfo> { culturaInvariante }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehiculo}/{action=Index}/{id?}");

app.Run();

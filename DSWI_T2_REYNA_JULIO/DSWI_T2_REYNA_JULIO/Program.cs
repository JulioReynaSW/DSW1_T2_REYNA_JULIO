
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DSW1_T2_REYNA_JULIO.Data.ConexionBD>();
builder.Services.AddScoped<
    DSW1_T2_REYNA_JULIO.Interfaces.IVehiculoRepository,
    DSW1_T2_REYNA_JULIO.Repositories.VehiculoRepository>();
builder.Services.AddScoped<
    DSW1_T2_REYNA_JULIO.Interfaces.IVehiculoService,
    DSW1_T2_REYNA_JULIO.Services.VehiculoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehiculo}/{action=Index}/{id?}");

app.Run();

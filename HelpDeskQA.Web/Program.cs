using HelpDeskQA.Application.Services;
using HelpDeskQA.Application.Validators;
using HelpDeskQA.Domain.Interfaces;
using HelpDeskQA.Infrastructure.Data;
using HelpDeskQA.Infrastructure.Repositories;
using HelpDeskQA.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Validators
builder.Services.AddScoped<IncidenciaValidator>();
builder.Services.AddScoped<UsuarioValidator>();

// Servicios de aplicación
builder.Services.AddScoped<ClasificadorIncidenciaService>();
builder.Services.AddScoped<IncidenciaService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IHistorialService, HistorialService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

// Repositorios
builder.Services.AddScoped<IIncidenciaRepository, IncidenciaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IHistorialRepository, HistorialRepository>();

// Sesión
builder.Services.AddSession();

var app = builder.Build();

// Crear base de datos y usuarios iniciales
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await SeedData.InicializarAsync(context);
}

// Configuración del pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Cuenta/Login");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activar sesión antes de Authorization
app.UseSession();

app.UseAuthorization();

// Ruta principal del sistema: primero login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

app.Run();
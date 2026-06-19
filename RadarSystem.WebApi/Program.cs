using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RadarSystem.Core.Interfaces;
using RadarSystem.Infrastructure.Data;
using RadarSystem.Infrastructure.Data.Repositories;
using RadarSystem.Simulator;
using RadarSystem.Tracking;
using RadarSystem.WebApi.Hubs;
using RadarSystem.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. CONFIGURACIÓN DE SERVICIOS
// =========================================================================

// Activamos el motor tradicional de Controladores de .NET
builder.Services.AddControllers();
builder.Services.AddSignalR();

// Configuración de base de datos e inyección de dependencias
builder.Services.AddDbContext<RadarDbContext>(opciones =>
    opciones.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRepositorioIncidentes, RepositorioIncidentes>();

builder.Services.AddTransient<IServicioTransmisionTactica, TransmisionTacticaSignalR>();
// Inyectamos tus capas modulares mediante sus métodos de extensión
builder.Services
    .AgregarAplicacion()
    .AgregarSimulador();

// Habilitamos CORS para la futura conexión con el Frontend
builder.Services.AddCors(opciones =>
{
    opciones.AddDefaultPolicy(politica =>
    {
        politica.SetIsOriginAllowed(origin => true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        ;
    });
});

var app = builder.Build();

// Ejecutamos la migración de base de datos para asegurar el esquema antes de iniciar
MigradorBaseDatos.Migrar(app.Services);

// =========================================================================
// 2. MIDDLEWARE Y ENRUTAMIENTO
// =========================================================================

app.UseCors();

// Le decimos a .NET que mapee las rutas de red basadas en los atributos de los controladores
app.MapControllers();
app.MapHub<RadarHub>("/radar");

app.Run();
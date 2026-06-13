using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RadarSystem.Tracking;
using RadarSystem.Simulator;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. CONFIGURACIÓN DE SERVICIOS
// =========================================================================

// Activamos el motor tradicional de Controladores de .NET
builder.Services.AddControllers();

// Inyectamos tus capas modulares mediante sus métodos de extensión
builder.Services
    .AgregarAplicacion()
    .AgregarSimulador();

// Habilitamos CORS para la futura conexión con el Frontend
builder.Services.AddCors(opciones =>
{
    opciones.AddDefaultPolicy(politica =>
    {
        politica.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// =========================================================================
// 2. MIDDLEWARE Y ENRUTAMIENTO
// =========================================================================

app.UseCors();

// Le decimos a .NET que mapee las rutas de red basadas en los atributos de los controladores
app.MapControllers();

app.Run();
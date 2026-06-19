using Microsoft.Extensions.DependencyInjection;

namespace RadarSystem.Tracking;

public static class Dependencias
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        // Registramos MediatR escaneando el ensamblado actual
        servicios.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Dependencias).Assembly));

        return servicios;
    }
}

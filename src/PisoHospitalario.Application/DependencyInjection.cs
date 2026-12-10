using Microsoft.Extensions.DependencyInjection;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAplicacion(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddScoped<IServicioSolicitudesExternas, ServicioSolicitudesExternas>();
        return services;
    }
}

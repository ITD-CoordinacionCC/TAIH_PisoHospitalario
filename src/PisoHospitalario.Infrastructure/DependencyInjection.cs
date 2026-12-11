using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Infrastructure.Integracion;
using PisoHospitalario.Infrastructure.Persistencia;

namespace PisoHospitalario.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Base principal ("Principal") para los comandos y réplica ("Lectura") para las consultas.
    /// Si no hay cadena "Lectura", las consultas usan la principal.
    /// </summary>
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuracion)
    {
        if (string.Equals(configuracion["BaseDatos:Proveedor"], "InMemory", StringComparison.OrdinalIgnoreCase))
        {
            // Solo para probar sin SQL Server: las dos bases comparten la misma memoria y se borran al cerrar.
            var raiz = new Microsoft.EntityFrameworkCore.Storage.InMemoryDatabaseRoot();
            services.AddDbContext<PisoEscrituraContext>(o => o.UseInMemoryDatabase("hospital_piso", raiz));
            services.AddDbContext<PisoLecturaContext>(o => o.UseInMemoryDatabase("hospital_piso", raiz));
        }
        else
        {
            var principal = configuracion.GetConnectionString("Principal")
                ?? throw new InvalidOperationException("Falta ConnectionStrings:Principal en appsettings.");
            var lectura = configuracion.GetConnectionString("Lectura") ?? principal;
            services.AddDbContext<PisoEscrituraContext>(o => o.UseSqlServer(principal));
            services.AddDbContext<PisoLecturaContext>(o => o.UseSqlServer(lectura).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
        }
        services.AddScoped<IPisoEscritura>(sp => sp.GetRequiredService<PisoEscrituraContext>());
        services.AddScoped<IPisoLectura>(sp => sp.GetRequiredService<PisoLecturaContext>());

        services.AddSingleton<IReloj, RelojMexico>();
        services.AddSingleton<IConfiguracionPiso>(new ConfiguracionPiso(configuracion["Modulos:Almacen:AreaSolicitanteId"]));
        services.AddScoped<IGeneradorFolios, GeneradorFolios>();

        services.Configure<OpcionesCuentaServicio>(configuracion.GetSection("CuentaServicio"));
        services.AddHttpClient("modulos");
        services.AddSingleton<ITokenServicio, TokenServicio>();
        services.AddSingleton<ClienteModulosSimulado>();
        services.AddScoped<ClienteModulosHttp>();
        services.AddScoped<IClienteModulos, ClienteModulos>();
        return services;
    }
}

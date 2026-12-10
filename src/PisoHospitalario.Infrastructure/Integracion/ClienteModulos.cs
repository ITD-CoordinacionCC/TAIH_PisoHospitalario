using Microsoft.Extensions.Configuration;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>Elige, por módulo, la versión simulada o la HTTP según "Modulos:{Nombre}:Modo" en la configuración.</summary>
public sealed class ClienteModulos(IConfiguration configuracion, ClienteModulosHttp http, ClienteModulosSimulado simulado) : IClienteModulos
{
    public Task<ResultadoExterno> EnviarAsync(string modulo, string ruta, object cuerpo, CancellationToken ct) =>
        Elegir(modulo).EnviarAsync(modulo, ruta, cuerpo, ct);

    public Task<ResultadoExterno> ConsultarAsync(string modulo, string ruta, CancellationToken ct) =>
        Elegir(modulo).ConsultarAsync(modulo, ruta, ct);

    private IClienteModulos Elegir(string modulo)
    {
        var nombre = NombresModulo.PorCodigo.TryGetValue(modulo, out var n) ? n : modulo;
        var modo = configuracion[$"Modulos:{nombre}:Modo"] ?? "Simulado";
        return string.Equals(modo, "Http", StringComparison.OrdinalIgnoreCase) ? http : simulado;
    }
}

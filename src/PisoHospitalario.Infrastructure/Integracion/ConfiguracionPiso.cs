using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>Datos de Piso tomados de appsettings.</summary>
public sealed class ConfiguracionPiso(string? areaSolicitanteAlmacen) : IConfiguracionPiso
{
    public string? AreaSolicitanteAlmacen { get; } = string.IsNullOrWhiteSpace(areaSolicitanteAlmacen) ? null : areaSolicitanteAlmacen;
}

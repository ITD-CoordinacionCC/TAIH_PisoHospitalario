namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>Sección "Modulos" de appsettings: URL base y modo (Simulado o Http) de cada módulo (sección 7 del contrato).</summary>
public sealed class OpcionesModulo
{
    public string UrlBase { get; set; } = string.Empty;
    public string Modo { get; set; } = "Simulado";
}

/// <summary>Cuenta de servicio de Piso para llamar a otros módulos (sección 4 del contrato).</summary>
public sealed class OpcionesCuentaServicio
{
    /// <summary>"Ninguno" (sin token, para la prueba del jueves) o "Seguridad" (lo pide a Seguridad).</summary>
    public string Modo { get; set; } = "Ninguno";
    public string ClientId { get; set; } = "piso";
    public string ClientSecret { get; set; } = string.Empty;
}

public static class NombresModulo
{
    /// <summary>Código del contrato → nombre de la llave en la sección "Modulos" de appsettings.</summary>
    public static readonly IReadOnlyDictionary<string, string> PorCodigo = new Dictionary<string, string>
    {
        ["SEG"] = "Seguridad", ["EXP"] = "Expediente", ["FAR"] = "Farmacia", ["ALM"] = "Almacen",
        ["IMG"] = "Imagenologia", ["BS"] = "BancoSangre", ["TS"] = "TrabajoSocial", ["QX"] = "Quirofano",
        ["CE"] = "ConsultaExterna", ["URG"] = "Urgencias"
    };
}

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>Sección "Modulos" de appsettings: URL base y modo (Simulado o Http) de cada módulo.</summary>
public sealed class OpcionesModulo
{
    public string UrlBase { get; set; } = string.Empty;
    public string Modo { get; set; } = "Simulado";
}

/// <summary>Cuenta de servicio de Piso para llamar a otros módulos.</summary>
public sealed class OpcionesCuentaServicio
{
    /// <summary>"Ninguno" (sin token), "Fijo" (usa Token tal cual, para pruebas) o "Seguridad" (lo pide a Seguridad).</summary>
    public string Modo { get; set; } = "Ninguno";
    public string ClientId { get; set; } = "piso";
    public string ClientSecret { get; set; } = string.Empty;
    /// <summary>Token para el modo "Fijo". Se pone con variable de entorno, nunca en el repositorio.</summary>
    public string? Token { get; set; }
}

public static class NombresModulo
{
    /// <summary>Código de módulo → nombre de la llave en la sección "Modulos" de appsettings.</summary>
    public static readonly IReadOnlyDictionary<string, string> PorCodigo = new Dictionary<string, string>
    {
        ["SEG"] = "Seguridad", ["EXP"] = "Expediente", ["FAR"] = "Farmacia", ["ALM"] = "Almacen",
        ["IMG"] = "Imagenologia", ["BS"] = "BancoSangre", ["TS"] = "TrabajoSocial", ["QX"] = "Quirofano",
        ["CE"] = "ConsultaExterna", ["URG"] = "Urgencias"
    };
}

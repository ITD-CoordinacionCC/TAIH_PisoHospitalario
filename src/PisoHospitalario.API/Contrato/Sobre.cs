namespace PisoHospitalario.API.Contrato;

/// <summary>Petición en el formato del contrato: { "data": { "type", "attributes" } } (sección 3).</summary>
public sealed class Sobre<T> where T : class
{
    public DatosSobre<T>? Data { get; set; }

    /// <summary>Los atributos de la petición. Si no vienen, responde 400 con el formato de errores.</summary>
    public T Atributos => Data?.Attributes
        ?? throw new Application.Comun.DatosInvalidosException("DATOS_REQUERIDOS", "La petición debe traer data.attributes.");
}

public sealed class DatosSobre<T> where T : class
{
    public string? Type { get; set; }
    public T? Attributes { get; set; }
}

/// <summary>Respuestas en el formato del contrato.</summary>
public static class Respuesta
{
    public static object Uno(string tipo, object atributos) => new { data = new { type = tipo, attributes = atributos } };

    /// <summary>En una lista, attributes es un arreglo (sección 3). Una lista vacía va como [].</summary>
    public static object Lista<T>(string tipo, IEnumerable<T> elementos) => new { data = new { type = tipo, attributes = elementos } };

    public static object Error(string codigo, string titulo, string detalle, int status) =>
        new { errors = new[] { new { code = codigo, title = titulo, detail = detalle, status } } };
}

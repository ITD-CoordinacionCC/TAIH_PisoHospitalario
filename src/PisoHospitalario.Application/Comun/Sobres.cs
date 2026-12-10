namespace PisoHospitalario.Application.Comun;

/// <summary>Arma el JSON del contrato: { "data": { "type", "attributes" } } (sección 3).</summary>
public static class Sobres
{
    public static object Crear(string tipo, object atributos) => new { data = new { type = tipo, attributes = atributos } };
}

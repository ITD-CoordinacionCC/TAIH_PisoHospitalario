namespace PisoHospitalario.Application.Comun;

/// <summary>Arma el JSON estándar: { "data": { "type", "attributes" } }.</summary>
public static class Sobres
{
    public static object Crear(string tipo, object atributos) => new { data = new { type = tipo, attributes = atributos } };
}

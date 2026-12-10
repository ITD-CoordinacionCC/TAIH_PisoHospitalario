using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Aseo, cambio de posición y movilidad (CU 29 y 30).</summary>
public class RegistroCuidado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = TiposCuidado.Aseo;
    public string? Observaciones { get; set; }
}

using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Procedimiento indicado y realizado (CU 32).</summary>
public class Procedimiento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public Guid? IndicadoPorUuid { get; set; }
    public DateTime FechaIndicado { get; set; }
    public Guid? RealizadoPorUuid { get; set; }
    public DateTime? FechaRealizado { get; set; }
    public string? Observaciones { get; set; }
}

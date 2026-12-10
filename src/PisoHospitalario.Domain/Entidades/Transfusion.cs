using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Transfusión aplicada de una unidad de Banco de Sangre (CU 39).</summary>
public class Transfusion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid SolicitudSangreId { get; set; }
    public string FolioEntrega { get; set; } = string.Empty;
    public string UnidadUid { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public Guid? ReporteDestinoId { get; set; }
}

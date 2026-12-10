using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Indicación médica (CU 11 y 12).</summary>
public class IndicacionMedica
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? MedicoUuid { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadosIndicacion.Activa;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public Guid? ModificadoPorUuid { get; set; }
    public string? Justificacion { get; set; }
}

using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Dieta asignada (CU 26 y 27).</summary>
public class Dieta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? MedicoUuid { get; set; }
    public string TipoDieta { get; set; } = string.Empty;
    public string? Indicaciones { get; set; }
    public string Estado { get; set; } = EstadosIndicacion.Activa;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaModificacion { get; set; }
}

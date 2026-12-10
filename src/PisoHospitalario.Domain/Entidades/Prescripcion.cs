using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Medicamento prescrito (CU 18 y 21).</summary>
public class Prescripcion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? MedicoUuid { get; set; }
    public string ClaveMedicamento { get; set; } = string.Empty;
    public string NombreMedicamento { get; set; } = string.Empty;
    public string Dosis { get; set; } = string.Empty;
    public string ViaAdministracion { get; set; } = string.Empty;
    public int FrecuenciaHoras { get; set; }
    public int? DuracionDias { get; set; }
    public DateTime FechaInicio { get; set; }
    public string Estado { get; set; } = EstadosIndicacion.Activa;
}

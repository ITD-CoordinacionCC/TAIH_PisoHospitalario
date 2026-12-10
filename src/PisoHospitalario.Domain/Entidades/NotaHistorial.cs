using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Nota del historial clínico de piso (CU 10).</summary>
public class NotaHistorial
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? MedicoUuid { get; set; }
    public DateTime Fecha { get; set; }
    public string Evolucion { get; set; } = string.Empty;
    public List<Diagnostico> Diagnosticos { get; set; } = new();
}

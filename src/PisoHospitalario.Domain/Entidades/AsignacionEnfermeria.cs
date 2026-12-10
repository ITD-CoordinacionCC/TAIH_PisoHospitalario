using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Paciente asignado a una enfermera en un turno (CU 9).</summary>
public class AsignacionEnfermeria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid EnfermeraUuid { get; set; }
    public string Turno { get; set; } = Turnos.Matutino;
    public DateOnly Fecha { get; set; }
}

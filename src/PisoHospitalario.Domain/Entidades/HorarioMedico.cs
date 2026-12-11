namespace PisoHospitalario.Domain.Entidades;

/// <summary>Horario en que un médico está en el piso (CU 53).</summary>
public class HorarioMedico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>personalUuid del médico (lo da Trabajo Social).</summary>
    public Guid MedicoUuid { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
}

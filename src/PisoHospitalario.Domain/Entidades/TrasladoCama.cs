using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Cambio de cama de un paciente (CU 6).</summary>
public class TrasladoCama
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid CamaOrigenId { get; set; }
    public Guid CamaDestinoId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
    public Guid? PersonalUuid { get; set; }
}

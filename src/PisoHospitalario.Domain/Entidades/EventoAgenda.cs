using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Evento de la agenda médica del piso (CU 44).</summary>
public class EventoAgenda
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public string Tipo { get; set; } = "PASE_VISITA";
    public DateTime FechaProgramada { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public Guid? ResponsableUuid { get; set; }
}

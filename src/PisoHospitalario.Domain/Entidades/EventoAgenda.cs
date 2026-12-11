using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Evento de la agenda médica del piso (CU 44 y CU 53 a 57).</summary>
public class EventoAgenda
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public string Tipo { get; set; } = TiposEventoAgenda.PaseVisita;
    public DateTime FechaProgramada { get; set; }
    public int DuracionMinutos { get; set; } = 30;
    public string Descripcion { get; set; } = string.Empty;
    /// <summary>Médico responsable (personalUuid de Trabajo Social).</summary>
    public Guid? ResponsableUuid { get; set; }
    public string Estado { get; set; } = EstadosEventoAgenda.Programado;
    public DateTime? FechaRealizado { get; set; }
    public string? Observaciones { get; set; }
    public string? MotivoCambio { get; set; }
}

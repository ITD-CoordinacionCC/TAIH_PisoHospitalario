using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Entrega y recepción de turno de enfermería (CU 16 y 17).</summary>
public class EntregaTurno
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Turno { get; set; } = Turnos.Matutino;
    public DateOnly Fecha { get; set; }
    public Guid? EntregaUuid { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public DateTime FechaEntrega { get; set; }
    public Guid? RecibeUuid { get; set; }
    public DateTime? FechaRecepcion { get; set; }
    public string? ObservacionesRecepcion { get; set; }
}

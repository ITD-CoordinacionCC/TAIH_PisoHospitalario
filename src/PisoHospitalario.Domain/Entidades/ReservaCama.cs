using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Solicitud de cama que llega de otro módulo (PH-1, CU 2 y CU 5).</summary>
public class ReservaCama
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FolioReserva { get; set; } = string.Empty;
    public string ModuloOrigen { get; set; } = string.Empty;
    public Guid? ClaveOrigen { get; set; }
    public string FolioReferencia { get; set; } = string.Empty;
    public Guid PacienteUuid { get; set; }
    public string Servicio { get; set; } = ServiciosCama.Hospitalizacion;
    public DateTime FechaIngresoEstimada { get; set; }
    public Guid? MedicoSolicitanteUuid { get; set; }
    public string? DiagnosticoIngreso { get; set; }
    public string? Motivo { get; set; }
    public string Prioridad { get; set; } = Prioridades.Normal;
    public string Estado { get; set; } = EstadosReserva.Solicitada;
    public Guid? CamaId { get; set; }
    public Cama? Cama { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaAsignacion { get; set; }
    public DateTime? FechaIngreso { get; set; }
    public string? MotivoRechazo { get; set; }
}

using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Entrega de un paciente por Quirófano (PH-5, CU 3).</summary>
public class IngresoPostoperatorio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FolioIngreso { get; set; } = string.Empty;
    public string ModuloOrigen { get; set; } = string.Empty;
    public Guid? ClaveOrigen { get; set; }
    public string FolioReferencia { get; set; } = string.Empty;
    public Guid? ReservaCamaId { get; set; }
    public Guid? HospitalizacionId { get; set; }
    public Guid PacienteUuid { get; set; }
    public string ProcedimientoRealizado { get; set; } = string.Empty;
    public string? TipoAnestesia { get; set; }
    public DateTime? HoraSalidaSala { get; set; }
    public string? IndicacionesPostoperatorias { get; set; }
    public Guid? EntregadoPorUuid { get; set; }
    public string Estado { get; set; } = "RECIBIDO";
    public DateTime FechaRegistro { get; set; }
}

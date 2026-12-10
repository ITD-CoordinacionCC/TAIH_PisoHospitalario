using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Pedido que Piso manda a otro módulo y su seguimiento (sección 7 del contrato).</summary>
public class SolicitudExterna
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FolioReferencia { get; set; } = string.Empty;
    public Guid ClaveOrigen { get; set; } = Guid.NewGuid();
    public string Modulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public Guid? HospitalizacionId { get; set; }
    public Guid? PacienteUuid { get; set; }
    public Guid? CamaId { get; set; }
    public string RutaEnvio { get; set; } = string.Empty;
    public string? RutaConsulta { get; set; }
    public string CuerpoJson { get; set; } = "{}";
    public string? FolioExterno { get; set; }
    public string? EstadoExterno { get; set; }
    public string EstadoEnvio { get; set; } = EstadosEnvio.Pendiente;
    public string? UltimoError { get; set; }
    public string? UltimaRespuestaJson { get; set; }
    public int Intentos { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}

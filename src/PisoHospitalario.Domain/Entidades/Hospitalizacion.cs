using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Estancia de un paciente en el piso (CU 3, 45, 46, 49 y 51).</summary>
public class Hospitalizacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FolioHospitalizacion { get; set; } = string.Empty;
    public Guid? ReservaCamaId { get; set; }
    public ReservaCama? ReservaCama { get; set; }
    public Guid PacienteUuid { get; set; }
    public Guid CamaId { get; set; }
    public Cama? Cama { get; set; }
    public string Servicio { get; set; } = ServiciosCama.Hospitalizacion;
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEgreso { get; set; }
    public string Estado { get; set; } = EstadosHospitalizacion.Hospitalizado;
    public string? TipoAlta { get; set; }
    public string? ResumenAlta { get; set; }
    public string? IndicacionesCasa { get; set; }
}

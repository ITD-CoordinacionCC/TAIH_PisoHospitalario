using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Tolerancia y consumo de alimentos (CU 28).</summary>
public class ConsumoAlimento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public DateTime Fecha { get; set; }
    public string Comida { get; set; } = string.Empty;
    public int PorcentajeConsumido { get; set; }
    public string Tolerancia { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Toma de signos vitales (CU 13, 14 y 15).</summary>
public class SignoVital
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public DateTime FechaToma { get; set; }
    public int PresionSistolica { get; set; }
    public int PresionDiastolica { get; set; }
    public int FrecuenciaCardiaca { get; set; }
    public int FrecuenciaRespiratoria { get; set; }
    public decimal TemperaturaC { get; set; }
    public int SaturacionO2 { get; set; }
    public decimal? PesoKg { get; set; }
    public decimal? TallaCm { get; set; }
    public bool FueraDeRango { get; set; }
    public string? Alertas { get; set; }
}

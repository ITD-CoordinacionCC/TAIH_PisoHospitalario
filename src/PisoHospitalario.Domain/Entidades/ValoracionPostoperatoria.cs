using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Valoración postoperatoria y sus complicaciones (CU 25).</summary>
public class ValoracionPostoperatoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? PersonalUuid { get; set; }
    public DateTime Fecha { get; set; }
    public int EscalaDolor { get; set; }
    public string EstadoHerida { get; set; } = string.Empty;
    public string NivelConciencia { get; set; } = string.Empty;
    public bool HayComplicacion { get; set; }
    public string? DescripcionComplicacion { get; set; }
}

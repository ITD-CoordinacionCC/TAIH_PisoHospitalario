using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Último consecutivo usado por prefijo y año, para generar folios.</summary>
public class FolioConsecutivo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Prefijo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public int Ultimo { get; set; }
}

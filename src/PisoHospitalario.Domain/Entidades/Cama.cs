using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Cama de una habitación (CU 4, 7 y 8).</summary>
public class Cama
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HabitacionId { get; set; }
    public Habitacion? Habitacion { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadosCama.Libre;
    public bool Activa { get; set; } = true;
}

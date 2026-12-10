using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Habitación del piso (CU 8).</summary>
public class Habitacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numero { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
    public List<Cama> Camas { get; set; } = new();
}

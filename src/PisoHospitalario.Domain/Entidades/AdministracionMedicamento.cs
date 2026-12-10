using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Registro de una dosis aplicada o no aplicada (CU 22 y 23).</summary>
public class AdministracionMedicamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PrescripcionId { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public DateTime Fecha { get; set; }
    public bool Aplicado { get; set; }
    public string? MotivoNoAplicado { get; set; }
}

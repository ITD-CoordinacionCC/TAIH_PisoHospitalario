using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Diagnóstico CIE-10 de una nota (formato de Expediente).</summary>
public class Diagnostico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid NotaHistorialId { get; set; }
    public string CodigoCie10 { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = "PRINCIPAL";
    public string Certeza { get; set; } = "PRESUNTIVO";
}

using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Domain.Entidades;

/// <summary>Riesgo de caídas (Morse) o de úlceras (Braden) (CU 31).</summary>
public class EvaluacionRiesgo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HospitalizacionId { get; set; }
    public Guid? EnfermeraUuid { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = TiposRiesgo.Caidas;
    public int Puntaje { get; set; }
    public string Nivel { get; set; } = string.Empty;
}

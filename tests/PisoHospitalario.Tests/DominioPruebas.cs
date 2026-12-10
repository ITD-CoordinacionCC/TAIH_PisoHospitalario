using PisoHospitalario.Domain.Reglas;

namespace PisoHospitalario.Tests;

/// <summary>Reglas del dominio: alertas de signos vitales (CU 15) y niveles de riesgo (CU 31).</summary>
public class DominioPruebas
{
    [Fact]
    public void SignosNormales_NoGeneranAlertas() =>
        Assert.Empty(ReglasSignosVitales.Evaluar(120, 80, 75, 16, 36.6m, 97));

    [Fact]
    public void FiebreYSaturacionBaja_GeneranDosAlertas()
    {
        var alertas = ReglasSignosVitales.Evaluar(120, 80, 75, 16, 38.5m, 89);
        Assert.Equal(2, alertas.Count);
    }

    [Theory]
    [InlineData(10, "BAJO")]
    [InlineData(30, "MODERADO")]
    [InlineData(50, "ALTO")]
    public void RiesgoDeCaidas_SeClasificaConLaEscalaDeMorse(int puntaje, string nivel) =>
        Assert.Equal(nivel, ReglasRiesgo.NivelCaidas(puntaje));

    [Theory]
    [InlineData(10, "ALTO")]
    [InlineData(14, "MODERADO")]
    [InlineData(17, "BAJO")]
    [InlineData(21, "SIN_RIESGO")]
    public void RiesgoDeUlceras_SeClasificaConLaEscalaDeBraden(int puntaje, string nivel) =>
        Assert.Equal(nivel, ReglasRiesgo.NivelUlceras(puntaje));
}

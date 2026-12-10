namespace PisoHospitalario.Domain.Reglas;

/// <summary>Rangos normales de signos vitales en adulto. Se usan para la alerta del CU 15.</summary>
public static class ReglasSignosVitales
{
    public static List<string> Evaluar(int sistolica, int diastolica, int frecuenciaCardiaca,
        int frecuenciaRespiratoria, decimal temperaturaC, int saturacionO2)
    {
        var alertas = new List<string>();
        if (sistolica < 90 || sistolica > 140) alertas.Add($"Presión sistólica fuera de rango ({sistolica} mmHg)");
        if (diastolica < 60 || diastolica > 90) alertas.Add($"Presión diastólica fuera de rango ({diastolica} mmHg)");
        if (frecuenciaCardiaca < 60 || frecuenciaCardiaca > 100) alertas.Add($"Frecuencia cardiaca fuera de rango ({frecuenciaCardiaca} lpm)");
        if (frecuenciaRespiratoria < 12 || frecuenciaRespiratoria > 20) alertas.Add($"Frecuencia respiratoria fuera de rango ({frecuenciaRespiratoria} rpm)");
        if (temperaturaC < 36.0m || temperaturaC > 37.5m) alertas.Add($"Temperatura fuera de rango ({temperaturaC} °C)");
        if (saturacionO2 < 92) alertas.Add($"Saturación de oxígeno baja ({saturacionO2} %)");
        return alertas;
    }
}

/// <summary>Niveles de riesgo del CU 31: escala de Morse (caídas) y de Braden (úlceras).</summary>
public static class ReglasRiesgo
{
    public static string NivelCaidas(int puntajeMorse) =>
        puntajeMorse >= 45 ? "ALTO" : puntajeMorse >= 25 ? "MODERADO" : "BAJO";

    public static string NivelUlceras(int puntajeBraden) =>
        puntajeBraden <= 12 ? "ALTO" : puntajeBraden <= 14 ? "MODERADO" : puntajeBraden <= 18 ? "BAJO" : "SIN_RIESGO";
}

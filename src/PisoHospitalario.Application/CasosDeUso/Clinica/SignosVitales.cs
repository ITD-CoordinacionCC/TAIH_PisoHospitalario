using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Entidades;
using PisoHospitalario.Domain.Reglas;

namespace PisoHospitalario.Application.CasosDeUso.Clinica;

/// <summary>CU 13 (monitorear signos vitales) y CU 15 (alerta si salen fuera de rango).</summary>
public sealed record RegistrarSignosVitalesCommand(
    string FolioHospitalizacion, int PresionSistolica, int PresionDiastolica, int FrecuenciaCardiaca, int FrecuenciaRespiratoria,
    decimal TemperaturaC, int SaturacionO2, decimal? PesoKg, decimal? TallaCm, DateTime? FechaToma) : IRequest<SignoVitalDto>;

public sealed class RegistrarSignosVitalesHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarSignosVitalesCommand, SignoVitalDto>
{
    public async Task<SignoVitalDto> Handle(RegistrarSignosVitalesCommand request, CancellationToken ct)
    {
        Busquedas.Validar(request.PresionSistolica is > 0 and < 300 && request.PresionDiastolica is > 0 and < 200,
            "PRESION_NO_VALIDA", "La presión arterial no es válida.");
        Busquedas.Validar(request.FrecuenciaCardiaca is > 0 and < 300 && request.FrecuenciaRespiratoria is > 0 and < 100,
            "FRECUENCIA_NO_VALIDA", "La frecuencia no es válida.");
        Busquedas.Validar(request.TemperaturaC is > 25 and < 45, "TEMPERATURA_NO_VALIDA", "La temperatura no es válida.");
        Busquedas.Validar(request.SaturacionO2 is > 0 and <= 100, "SATURACION_NO_VALIDA", "La saturación va de 1 a 100.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var alertas = ReglasSignosVitales.Evaluar(request.PresionSistolica, request.PresionDiastolica, request.FrecuenciaCardiaca,
            request.FrecuenciaRespiratoria, request.TemperaturaC, request.SaturacionO2);
        var signo = new SignoVital
        {
            HospitalizacionId = h.Id, EnfermeraUuid = usuario.PersonalUuid, FechaToma = request.FechaToma ?? reloj.Ahora,
            PresionSistolica = request.PresionSistolica, PresionDiastolica = request.PresionDiastolica,
            FrecuenciaCardiaca = request.FrecuenciaCardiaca, FrecuenciaRespiratoria = request.FrecuenciaRespiratoria,
            TemperaturaC = request.TemperaturaC, SaturacionO2 = request.SaturacionO2, PesoKg = request.PesoKg, TallaCm = request.TallaCm,
            FueraDeRango = alertas.Count > 0, Alertas = alertas.Count > 0 ? string.Join(" | ", alertas) : null
        };
        db.SignosVitales.Add(signo);
        await db.SaveChangesAsync(ct);
        return Mapear(signo);
    }

    internal static SignoVitalDto Mapear(SignoVital s) => new(
        s.Id, s.FechaToma, s.PresionSistolica, s.PresionDiastolica, s.FrecuenciaCardiaca, s.FrecuenciaRespiratoria,
        s.TemperaturaC, s.SaturacionO2, s.PesoKg, s.TallaCm, s.FueraDeRango,
        s.Alertas is null ? Array.Empty<string>() : s.Alertas.Split(" | "));
}

/// <summary>CU 14: consultar la gráfica (historial) de signos vitales.</summary>
public sealed record ConsultarSignosVitalesQuery(string FolioHospitalizacion) : IRequest<IReadOnlyList<SignoVitalDto>>;

public sealed class ConsultarSignosVitalesHandler(IPisoLectura db) : IRequestHandler<ConsultarSignosVitalesQuery, IReadOnlyList<SignoVitalDto>>
{
    public async Task<IReadOnlyList<SignoVitalDto>> Handle(ConsultarSignosVitalesQuery request, CancellationToken ct)
    {
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        var lista = await db.SignosVitales.AsNoTracking().Where(s => s.HospitalizacionId == h.Id).OrderBy(s => s.FechaToma).ToListAsync(ct);
        return lista.Select(RegistrarSignosVitalesHandler.Mapear).ToList();
    }
}

namespace PisoHospitalario.Application.CasosDeUso.Clinica;

public sealed record DiagnosticoDto(string CodigoCie10, string Descripcion, string Tipo, string Certeza);
public sealed record NotaHistorialDto(Guid Id, DateTime Fecha, Guid? MedicoUuid, string Evolucion, IReadOnlyList<DiagnosticoDto> Diagnosticos);
public sealed record IndicacionDto(Guid Id, string Descripcion, string Estado, DateTime FechaInicio, DateTime? FechaModificacion, string? Justificacion);
public sealed record SignoVitalDto(
    Guid Id, DateTime FechaToma, int PresionSistolica, int PresionDiastolica, int FrecuenciaCardiaca, int FrecuenciaRespiratoria,
    decimal TemperaturaC, int SaturacionO2, decimal? PesoKg, decimal? TallaCm, bool FueraDeRango, IReadOnlyList<string> Alertas);
public sealed record RegistroDto(Guid Id, DateTime Fecha, string Tipo, string Detalle);
public sealed record DietaDto(Guid Id, string TipoDieta, string? Indicaciones, string Estado, DateTime FechaInicio);
public sealed record ProcedimientoDto(Guid Id, string Descripcion, DateTime FechaIndicado, DateTime? FechaRealizado, string? Observaciones);
public sealed record EventoAgendaDto(Guid Id, string Tipo, DateTime FechaProgramada, string Descripcion, string Habitacion, string Cama);

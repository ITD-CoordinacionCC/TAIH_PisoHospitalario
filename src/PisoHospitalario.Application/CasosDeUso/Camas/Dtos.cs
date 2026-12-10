namespace PisoHospitalario.Application.CasosDeUso.Camas;

public sealed record CamaDto(string Habitacion, string Cama, string Estado);

public sealed record HabitacionDto(string Habitacion, IReadOnlyList<CamaDto> Camas);

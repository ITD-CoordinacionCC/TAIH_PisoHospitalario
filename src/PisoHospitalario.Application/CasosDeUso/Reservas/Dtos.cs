using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Reservas;

/// <summary>Respuesta de PH-1.</summary>
public sealed record ReservaCamaCreadaDto(string FolioReserva, string Servicio, string Estado, string? Habitacion, string? Cama);

/// <summary>Respuesta de PH-2.</summary>
public sealed record ReservaCamaDto(
    string FolioReserva, string ModuloOrigen, string FolioReferencia, Guid PacienteUuid, string Servicio, string Estado,
    string Prioridad, string? Habitacion, string? Cama, DateTime FechaSolicitud, DateTime? FechaAsignacion,
    DateTime? FechaIngreso, string? MotivoRechazo)
{
    public static ReservaCamaDto Desde(ReservaCama r) => new(
        r.FolioReserva, r.ModuloOrigen, r.FolioReferencia, r.PacienteUuid, r.Servicio, r.Estado, r.Prioridad,
        r.Cama?.Habitacion?.Numero, r.Cama?.Numero, r.FechaSolicitud, r.FechaAsignacion, r.FechaIngreso, r.MotivoRechazo);
}

/// <summary>Respuesta de PH-5.</summary>
public sealed record IngresoPostoperatorioCreadoDto(string FolioIngreso, string Estado);

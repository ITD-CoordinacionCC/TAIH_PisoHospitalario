using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>Respuesta de PH-4 y de los casos de uso de estancia.</summary>
public sealed record HospitalizacionDto(
    string FolioHospitalizacion, string? FolioReserva, Guid PacienteUuid, string Servicio,
    string Habitacion, string Cama, DateTime FechaIngreso, string Estado)
{
    public static HospitalizacionDto Desde(Hospitalizacion h) => new(
        h.FolioHospitalizacion, h.ReservaCama?.FolioReserva, h.PacienteUuid, h.Servicio,
        h.Cama?.Habitacion?.Numero ?? string.Empty, h.Cama?.Numero ?? string.Empty, h.FechaIngreso, h.Estado);
}

public sealed record PersonalDto(Guid PersonalUuid, string Nombre, string Rol);

/// <summary>Lista que viene de otro módulo; Disponible=false si no respondió.</summary>
public sealed record ListaExternaDto<T>(bool Disponible, IReadOnlyList<T> Elementos);

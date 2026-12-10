using System.Text.Json;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

/// <summary>Un pedido de Piso a otro módulo y lo último que se sabe de él.</summary>
public sealed record SolicitudExternaDto(
    string FolioReferencia, string Modulo, string Tipo, string EstadoEnvio, string? FolioExterno, string? EstadoExterno,
    DateTime FechaCreacion, DateTime? FechaActualizacion, string? UltimoError, JsonElement? UltimaRespuesta)
{
    public static SolicitudExternaDto Desde(SolicitudExterna s) => new(
        s.FolioReferencia, s.Modulo, s.Tipo, s.EstadoEnvio, s.FolioExterno, s.EstadoExterno,
        s.FechaCreacion, s.FechaActualizacion, s.UltimoError,
        s.UltimaRespuestaJson is null ? null : JsonSerializer.Deserialize<JsonElement>(s.UltimaRespuestaJson));
}

/// <summary>Datos de un catálogo de otro módulo. Disponible=false si el módulo no respondió.</summary>
public sealed record CatalogoExternoDto(bool Disponible, JsonElement? Datos);

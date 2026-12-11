using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

/// <summary>
/// Consultar en qué va un pedido: CU 20 (medicamento), 34 (insumos), 36 (resultado de estudio),
/// 38 (hemoderivados), 41 (Trabajo Social), 43 (cierre de falla) y 47 (cita).
/// Piso pregunta al otro módulo con su GET (el que pide, pregunta).
/// </summary>
public sealed record ActualizarSolicitudExternaCommand(string FolioReferencia) : IRequest<SolicitudExternaDto>;

public sealed class ActualizarSolicitudExternaHandler(IPisoEscritura db, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<ActualizarSolicitudExternaCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(ActualizarSolicitudExternaCommand request, CancellationToken ct)
    {
        var solicitud = await solicitudes.ActualizarEstadoAsync(request.FolioReferencia, ct);

        // CU 43: CERRADO quiere decir que el reporte ya tiene resolución. La cama solo se libera
        // si Almacén indica que el equipo quedó disponible (si se dio de baja, sigue en mantenimiento).
        if (solicitud.Tipo == TiposSolicitudExterna.Falla && solicitud.EstadoExterno == "CERRADO" && solicitud.CamaId is { } camaId
            && RespuestaFalla.EquipoDisponible(solicitud.UltimaRespuestaJson))
        {
            var cama = await db.Camas.FirstAsync(c => c.Id == camaId, ct);
            if (cama.Estado == EstadosCama.EnMantenimiento)
            {
                cama.Estado = EstadosCama.Libre;
                await db.SaveChangesAsync(ct);
            }
        }
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>Lee en la respuesta de Almacén si el equipo quedó disponible al cerrar un reporte de falla.</summary>
public static class RespuestaFalla
{
    private static readonly string[] EstadosDisponible = { "DISPONIBLE", "OPERATIVO", "EN_SERVICIO" };

    /// <summary>true si la respuesta trae equipoDisponible: true o estadoEquipo DISPONIBLE / OPERATIVO / EN_SERVICIO.</summary>
    public static bool EquipoDisponible(string? respuestaJson)
    {
        var respuesta = ResultadoExterno.DesdeJson(respuestaJson);
        if (respuesta.LeerTexto("equipoDisponible") is { } disponible) return disponible.Equals("true", StringComparison.OrdinalIgnoreCase);
        var estado = respuesta.LeerTexto("estadoEquipo");
        return estado is not null && EstadosDisponible.Contains(estado.ToUpperInvariant());
    }
}

/// <summary>Lista de pedidos a otros módulos de una hospitalización (o todos los pendientes de envío).</summary>
public sealed record ConsultarSolicitudesExternasQuery(string? FolioHospitalizacion, string? EstadoEnvio) : IRequest<IReadOnlyList<SolicitudExternaDto>>;

public sealed class ConsultarSolicitudesExternasHandler(IPisoLectura db)
    : IRequestHandler<ConsultarSolicitudesExternasQuery, IReadOnlyList<SolicitudExternaDto>>
{
    public async Task<IReadOnlyList<SolicitudExternaDto>> Handle(ConsultarSolicitudesExternasQuery request, CancellationToken ct)
    {
        var consulta = db.SolicitudesExternas.AsNoTracking().AsQueryable();
        if (request.FolioHospitalizacion is not null)
        {
            var id = await db.Hospitalizaciones.Where(h => h.FolioHospitalizacion == request.FolioHospitalizacion)
                .Select(h => (Guid?)h.Id).FirstOrDefaultAsync(ct)
                ?? throw new NoEncontradoException("HOSPITALIZACION_NO_ENCONTRADA", "No existe una hospitalización con ese folio.");
            consulta = consulta.Where(s => s.HospitalizacionId == id);
        }
        if (request.EstadoEnvio is not null) consulta = consulta.Where(s => s.EstadoEnvio == request.EstadoEnvio);

        var lista = await consulta.OrderByDescending(s => s.FechaCreacion).ToListAsync(ct);
        return lista.Select(SolicitudExternaDto.Desde).ToList();
    }
}

/// <summary>Reenvía los pedidos que se quedaron PENDIENTES porque el otro módulo no respondió.</summary>
public sealed record ReintentarPendientesCommand : IRequest<int>;

public sealed class ReintentarPendientesHandler(IServicioSolicitudesExternas solicitudes) : IRequestHandler<ReintentarPendientesCommand, int>
{
    public Task<int> Handle(ReintentarPendientesCommand request, CancellationToken ct) => solicitudes.ReintentarPendientesAsync(ct);
}

/// <summary>
/// Catálogos y consultas de otros módulos que Piso solo muestra: procedimientos de Quirófano (CU 24),
/// medicamentos y existencias de Farmacia (CU 18), insumos de Almacén (CU 33),
/// disponibilidad y entregas de Banco de Sangre (CU 37 y 39).
/// </summary>
public sealed record ConsultarCatalogoExternoQuery(string Modulo, string Ruta) : IRequest<CatalogoExternoDto>;

public sealed class ConsultarCatalogoExternoHandler(IClienteModulos cliente) : IRequestHandler<ConsultarCatalogoExternoQuery, CatalogoExternoDto>
{
    public async Task<CatalogoExternoDto> Handle(ConsultarCatalogoExternoQuery request, CancellationToken ct)
    {
        var resultado = await cliente.ConsultarAsync(request.Modulo, request.Ruta, ct);
        if (resultado.Disponible && resultado.Status == 404)
            throw new NoEncontradoException("NO_ENCONTRADO_EN_MODULO", $"El módulo {request.Modulo} no encontró lo que se buscó.");
        return new CatalogoExternoDto(resultado.Exito, resultado.Exito ? resultado.Cuerpo : null);
    }
}

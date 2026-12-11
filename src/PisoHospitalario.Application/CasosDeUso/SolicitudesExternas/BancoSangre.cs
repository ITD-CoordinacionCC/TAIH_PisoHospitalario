using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

/// <summary>
/// CU 37: solicitar hemoderivados a Banco de Sangre (convención v0.3.0, JSON plano).
/// Con folioSolicitudOriginal se pide un adicional sobre una solicitud anterior.
/// </summary>
public sealed record SolicitarHemoderivadosCommand(
    string FolioHospitalizacion, string Componente, int Cantidad, string? Prioridad, string? FolioSolicitudOriginal) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarHemoderivadosHandler(IPisoEscritura db, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarHemoderivadosCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(SolicitarHemoderivadosCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Componente, ComponentesSangre.Todos, "componente");
        Busquedas.Validar(request.Cantidad > 0, "CANTIDAD_NO_VALIDA", "La cantidad debe ser un entero positivo.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var esAdicional = !string.IsNullOrWhiteSpace(request.FolioSolicitudOriginal);

        var ruta = esAdicional
            ? $"/api/v1/solicitudes/{Uri.EscapeDataString(request.FolioSolicitudOriginal!)}/adicionales"
            : "/api/v1/solicitudes";

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Sangre, Modulos.BancoSangre, TiposSolicitudExterna.Sangre, ruta, "/api/v1/solicitudes/{folio}",
            (_, clave) => esAdicional
                ? new { uidSolicitudOrigen = clave, componente = request.Componente, cantidad = request.Cantidad, prioridad }
                : new { uidSolicitudOrigen = clave, uidPaciente = h.PacienteUuid, componente = request.Componente, cantidad = request.Cantidad, prioridad },
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>
/// CU 39 (recepción): la enfermera confirma a Banco de Sangre las unidades que recibió físicamente
/// (POST /api/v1/entregas/{folioEntrega}/recepciones). Si falta alguna unidad, se agrega una observación.
/// El folioEntrega y los unidadUid salen de la consulta por folio de la solicitud (o del comprobante).
/// </summary>
public sealed record RegistrarRecepcionSangreCommand(
    string FolioHospitalizacion, string FolioSolicitudSangre, string FolioEntrega,
    IReadOnlyList<string> UnidadesRecibidas, string? Observacion) : IRequest<SolicitudExternaDto>;

public sealed class RegistrarRecepcionSangreHandler(IPisoEscritura db, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<RegistrarRecepcionSangreCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(RegistrarRecepcionSangreCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.FolioEntrega), "FOLIO_ENTREGA_REQUERIDO", "Captura el folio de entrega.");
        var unidades = (request.UnidadesRecibidas ?? []).Where(u => !string.IsNullOrWhiteSpace(u)).Select(u => u.Trim()).Distinct().ToList();
        Busquedas.Validar(unidades.Count > 0, "UNIDADES_REQUERIDAS", "Indica al menos una unidad recibida.");
        Busquedas.Validar(unidades.All(u => Guid.TryParse(u, out _)), "UNIDAD_NO_VALIDA", "Cada unidad debe ser el UID (UUID) que viene en la entrega de Banco de Sangre.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        _ = await db.SolicitudesExternas.FirstOrDefaultAsync(s =>
            s.FolioReferencia == request.FolioSolicitudSangre && s.Tipo == TiposSolicitudExterna.Sangre && s.HospitalizacionId == h.Id, ct)
            ?? throw new NoEncontradoException("SOLICITUD_SANGRE_NO_ENCONTRADA", "Esa solicitud de sangre no es de este paciente.");

        var ruta = $"/api/v1/entregas/{Uri.EscapeDataString(request.FolioEntrega)}/recepciones";
        var recepcion = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.RecepcionSangre, Modulos.BancoSangre, TiposSolicitudExterna.RecepcionSangre, ruta, null,
            // BS no acepta campos de más ni null: la observación solo va cuando hay texto.
            (_, clave) => CuerpoBancoSangre.SinNulos(new Dictionary<string, object?>
            {
                ["idOperacionOrigen"] = clave,
                ["unidadesRecibidas"] = unidades,
                ["observacion"] = string.IsNullOrWhiteSpace(request.Observacion) ? null : request.Observacion.Trim()
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(recepcion);
    }
}

public sealed record TransfusionDto(Guid Id, string FolioEntrega, string UnidadUid, DateTime FechaInicio, DateTime? FechaFin, SolicitudExternaDto ReporteBancoSangre);

/// <summary>
/// CU 39: registrar una transfusión aplicada. La enfermera captura el folioEntrega y el unidadUid
/// del comprobante; Piso reporta la unidad como TRANSFUNDIDA a Banco de Sangre.
/// </summary>
public sealed record RegistrarTransfusionCommand(
    string FolioHospitalizacion, string FolioSolicitudSangre, string FolioEntrega, string UnidadUid,
    DateTime FechaInicio, DateTime? FechaFin) : IRequest<TransfusionDto>;

public sealed class RegistrarTransfusionHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<RegistrarTransfusionCommand, TransfusionDto>
{
    public async Task<TransfusionDto> Handle(RegistrarTransfusionCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.FolioEntrega), "FOLIO_ENTREGA_REQUERIDO", "Captura el folio de entrega del comprobante.");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.UnidadUid), "UNIDAD_REQUERIDA", "Captura el UID de la unidad.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var solicitudSangre = await db.SolicitudesExternas.FirstOrDefaultAsync(s =>
            s.FolioReferencia == request.FolioSolicitudSangre && s.Tipo == TiposSolicitudExterna.Sangre && s.HospitalizacionId == h.Id, ct)
            ?? throw new NoEncontradoException("SOLICITUD_SANGRE_NO_ENCONTRADA", "Esa solicitud de sangre no es de este paciente.");
        if (await db.Transfusiones.AnyAsync(t => t.FolioEntrega == request.FolioEntrega && t.UnidadUid == request.UnidadUid, ct))
            throw new ConflictoException("UNIDAD_YA_REGISTRADA", "Esa unidad ya se registró como transfundida.");

        var ruta = $"/api/v1/entregas/{Uri.EscapeDataString(request.FolioEntrega)}/unidades/{Uri.EscapeDataString(request.UnidadUid)}/destinos";
        var reporte = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Transfusion, Modulos.BancoSangre, TiposSolicitudExterna.Transfusion, ruta, null,
            // Banco de Sangre usa fechas en UTC con Z.
            (_, clave) => new { idOperacionOrigen = clave, destino = "TRANSFUNDIDA", informadoEn = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") },
            h.Id, h.PacienteUuid), ct);

        var transfusion = new Transfusion
        {
            HospitalizacionId = h.Id, SolicitudSangreId = solicitudSangre.Id, FolioEntrega = request.FolioEntrega,
            UnidadUid = request.UnidadUid, FechaInicio = request.FechaInicio, FechaFin = request.FechaFin,
            EnfermeraUuid = usuario.PersonalUuid, ReporteDestinoId = reporte.Id
        };
        db.Transfusiones.Add(transfusion);
        await db.SaveChangesAsync(ct);
        return new TransfusionDto(transfusion.Id, transfusion.FolioEntrega, transfusion.UnidadUid, transfusion.FechaInicio,
            transfusion.FechaFin, SolicitudExternaDto.Desde(reporte));
    }
}

/// <summary>
/// CU 40: reportar una reacción transfusional (POST /api/v1/reportes-eventos de BS).
/// BS solo acepta idOperacionOrigen, folioEntrega, folioSolicitud, unidadUid, uidPaciente y descripcion;
/// la gravedad va al inicio de la descripción.
/// </summary>
public sealed record ReportarReaccionTransfusionalCommand(
    string FolioHospitalizacion, string? FolioEntrega, string? UnidadUid, string Gravedad, string Descripcion) : IRequest<SolicitudExternaDto>;

public sealed class ReportarReaccionTransfusionalHandler(IPisoEscritura db, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<ReportarReaccionTransfusionalCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(ReportarReaccionTransfusionalCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Gravedad, new[] { "LEVE", "MODERADA", "GRAVE" }, "gravedad");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Describe la reacción.");
        var unidad = string.IsNullOrWhiteSpace(request.UnidadUid) ? null : request.UnidadUid.Trim();
        Busquedas.Validar(unidad is null || Guid.TryParse(unidad, out _), "UNIDAD_NO_VALIDA", "El UID de la unidad debe ser un UUID.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Reaccion, Modulos.BancoSangre, TiposSolicitudExterna.ReaccionTransfusional, "/api/v1/reportes-eventos", null,
            (_, clave) => CuerpoBancoSangre.SinNulos(new Dictionary<string, object?>
            {
                ["idOperacionOrigen"] = clave,
                ["uidPaciente"] = h.PacienteUuid,
                ["folioEntrega"] = string.IsNullOrWhiteSpace(request.FolioEntrega) ? null : request.FolioEntrega.Trim(),
                ["unidadUid"] = unidad,
                ["descripcion"] = $"Gravedad {request.Gravedad}. {request.Descripcion.Trim()}"
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>Banco de Sangre rechaza campos con null, así que se quitan antes de mandar.</summary>
internal static class CuerpoBancoSangre
{
    public static Dictionary<string, object> SinNulos(Dictionary<string, object?> campos) =>
        campos.Where(c => c.Value is not null).ToDictionary(c => c.Key, c => c.Value!);
}

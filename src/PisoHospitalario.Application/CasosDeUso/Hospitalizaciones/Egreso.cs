using MediatR;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

public sealed record EgresoDto(HospitalizacionDto Hospitalizacion, SolicitudExternaDto AvisoTrabajoSocial);

/// <summary>
/// CU 45: recibir el alta médica y avisar a Trabajo Social para el seguimiento.
/// El alta la da otro módulo (por definir); mientras tanto se registra aquí.
/// </summary>
public sealed record RegistrarAltaCommand(string FolioHospitalizacion, string TipoAlta, string? Motivo) : IRequest<EgresoDto>;

public sealed class RegistrarAltaHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<RegistrarAltaCommand, EgresoDto>
{
    public async Task<EgresoDto> Handle(RegistrarAltaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.TipoAlta, new[] { TiposAlta.Mejoria, TiposAlta.Traslado, TiposAlta.Voluntaria }, "tipoAlta");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        Egresar(h, request.TipoAlta, reloj.Ahora);

        var aviso = await solicitudes.CrearYEnviarAsync(SolicitudesTrabajoSocial.Crear(h, usuario.PersonalUuid,
            "SEGUIMIENTO_ALTA", request.Motivo ?? $"Alta por {request.TipoAlta.ToLowerInvariant()}", Prioridades.Normal), ct);
        return new EgresoDto(HospitalizacionDto.Desde(h), SolicitudExternaDto.Desde(aviso));
    }

    internal static void Egresar(Hospitalizacion h, string tipoAlta, DateTime fecha)
    {
        h.Estado = EstadosHospitalizacion.Egresado;
        h.TipoAlta = tipoAlta;
        h.FechaEgreso = fecha;
        if (h.Cama is not null) h.Cama.Estado = EstadosCama.EnLimpieza;
    }
}

/// <summary>CU 49: notificar a Trabajo Social el fallecimiento de un paciente en piso.</summary>
public sealed record NotificarDefuncionCommand(string FolioHospitalizacion, DateTime FechaDefuncion, string Causa) : IRequest<EgresoDto>;

public sealed class NotificarDefuncionHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<NotificarDefuncionCommand, EgresoDto>
{
    public async Task<EgresoDto> Handle(NotificarDefuncionCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Causa), "CAUSA_REQUERIDA", "Indica la causa de la defunción.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        RegistrarAltaHandler.Egresar(h, TiposAlta.Defuncion, request.FechaDefuncion);

        var aviso = await solicitudes.CrearYEnviarAsync(SolicitudesTrabajoSocial.Crear(h, usuario.PersonalUuid, "DEFUNCION",
            $"Defunción el {request.FechaDefuncion:yyyy-MM-dd HH:mm}. Causa: {request.Causa}", Prioridades.Urgente), ct);
        return new EgresoDto(HospitalizacionDto.Desde(h), SolicitudExternaDto.Desde(aviso));
    }
}

/// <summary>CU 46: generar el resumen de alta y las indicaciones para casa.</summary>
public sealed record GenerarResumenAltaCommand(string FolioHospitalizacion, string Resumen, string IndicacionesCasa) : IRequest<HospitalizacionDto>;

public sealed class GenerarResumenAltaHandler(IPisoEscritura db) : IRequestHandler<GenerarResumenAltaCommand, HospitalizacionDto>
{
    public async Task<HospitalizacionDto> Handle(GenerarResumenAltaCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Resumen), "RESUMEN_REQUERIDO", "El resumen es obligatorio.");
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        h.ResumenAlta = request.Resumen;
        h.IndicacionesCasa = request.IndicacionesCasa;
        await db.SaveChangesAsync(ct);
        return HospitalizacionDto.Desde(h);
    }
}

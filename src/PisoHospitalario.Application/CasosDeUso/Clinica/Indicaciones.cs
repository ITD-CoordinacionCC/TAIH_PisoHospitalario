using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Clinica;

/// <summary>CU 11: emitir una indicación médica.</summary>
public sealed record EmitirIndicacionCommand(string FolioHospitalizacion, string Descripcion) : IRequest<IndicacionDto>;

public sealed class EmitirIndicacionHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<EmitirIndicacionCommand, IndicacionDto>
{
    public async Task<IndicacionDto> Handle(EmitirIndicacionCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Escribe la indicación.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var indicacion = new IndicacionMedica
        {
            HospitalizacionId = h.Id, MedicoUuid = usuario.PersonalUuid, Descripcion = request.Descripcion,
            Estado = EstadosIndicacion.Activa, FechaInicio = reloj.Ahora
        };
        db.IndicacionesMedicas.Add(indicacion);
        await db.SaveChangesAsync(ct);
        return Mapear(indicacion);
    }

    internal static IndicacionDto Mapear(IndicacionMedica i) =>
        new(i.Id, i.Descripcion, i.Estado, i.FechaInicio, i.FechaModificacion, i.Justificacion);
}

/// <summary>CU 12: modificar o suspender una indicación. Lo puede hacer el médico o la enfermera, siempre con justificación.</summary>
public sealed record ModificarIndicacionCommand(Guid IndicacionId, string Accion, string? NuevaDescripcion, string Justificacion) : IRequest<IndicacionDto>;

public sealed class ModificarIndicacionHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<ModificarIndicacionCommand, IndicacionDto>
{
    public async Task<IndicacionDto> Handle(ModificarIndicacionCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Accion, new[] { "MODIFICAR", "SUSPENDER" }, "accion");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Justificacion), "JUSTIFICACION_REQUERIDA", "La justificación es obligatoria.");
        if (request.Accion == "MODIFICAR")
            Busquedas.Validar(!string.IsNullOrWhiteSpace(request.NuevaDescripcion), "DESCRIPCION_REQUERIDA", "Escribe la nueva indicación.");

        var indicacion = await db.IndicacionesMedicas.FirstOrDefaultAsync(i => i.Id == request.IndicacionId, ct)
            ?? throw new NoEncontradoException("INDICACION_NO_ENCONTRADA", "No existe esa indicación.");
        if (indicacion.Estado == EstadosIndicacion.Suspendida)
            throw new ConflictoException("INDICACION_SUSPENDIDA", "La indicación ya está suspendida.");

        indicacion.Estado = request.Accion == "SUSPENDER" ? EstadosIndicacion.Suspendida : EstadosIndicacion.Modificada;
        if (request.Accion == "MODIFICAR") indicacion.Descripcion = request.NuevaDescripcion!;
        indicacion.Justificacion = request.Justificacion;
        indicacion.FechaModificacion = reloj.Ahora;
        indicacion.ModificadoPorUuid = usuario.PersonalUuid;
        await db.SaveChangesAsync(ct);
        return EmitirIndicacionHandler.Mapear(indicacion);
    }
}

/// <summary>CU 11 y 12: indicaciones de una hospitalización.</summary>
public sealed record ConsultarIndicacionesQuery(string FolioHospitalizacion) : IRequest<IReadOnlyList<IndicacionDto>>;

public sealed class ConsultarIndicacionesHandler(IPisoLectura db) : IRequestHandler<ConsultarIndicacionesQuery, IReadOnlyList<IndicacionDto>>
{
    public async Task<IReadOnlyList<IndicacionDto>> Handle(ConsultarIndicacionesQuery request, CancellationToken ct)
    {
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        var lista = await db.IndicacionesMedicas.AsNoTracking().Where(i => i.HospitalizacionId == h.Id)
            .OrderByDescending(i => i.FechaInicio).ToListAsync(ct);
        return lista.Select(EmitirIndicacionHandler.Mapear).ToList();
    }
}

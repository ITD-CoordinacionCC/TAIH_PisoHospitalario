using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Turnos;

public sealed record EntregaTurnoDto(
    Guid Id, string Turno, DateOnly Fecha, Guid? EntregaUuid, string Observaciones, DateTime FechaEntrega,
    Guid? RecibeUuid, DateTime? FechaRecepcion, string? ObservacionesRecepcion)
{
    public static EntregaTurnoDto Desde(EntregaTurno e) => new(e.Id, e.Turno, e.Fecha, e.EntregaUuid, e.Observaciones, e.FechaEntrega,
        e.RecibeUuid, e.FechaRecepcion, e.ObservacionesRecepcion);
}

/// <summary>CU 16: registrar la entrega de turno.</summary>
public sealed record RegistrarEntregaTurnoCommand(string Turno, DateOnly Fecha, string Observaciones) : IRequest<EntregaTurnoDto>;

public sealed class RegistrarEntregaTurnoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<RegistrarEntregaTurnoCommand, EntregaTurnoDto>
{
    public async Task<EntregaTurnoDto> Handle(RegistrarEntregaTurnoCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Turno, Domain.Constantes.Turnos.Todos, "turno");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Observaciones), "OBSERVACIONES_REQUERIDAS", "Escribe las novedades del turno.");
        var entrega = new EntregaTurno
        {
            Turno = request.Turno, Fecha = request.Fecha, EntregaUuid = usuario.PersonalUuid,
            Observaciones = request.Observaciones, FechaEntrega = reloj.Ahora
        };
        db.EntregasTurno.Add(entrega);
        await db.SaveChangesAsync(ct);
        return EntregaTurnoDto.Desde(entrega);
    }
}

/// <summary>CU 17: registrar la recepción del turno.</summary>
public sealed record RegistrarRecepcionTurnoCommand(Guid EntregaId, string? Observaciones) : IRequest<EntregaTurnoDto>;

public sealed class RegistrarRecepcionTurnoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<RegistrarRecepcionTurnoCommand, EntregaTurnoDto>
{
    public async Task<EntregaTurnoDto> Handle(RegistrarRecepcionTurnoCommand request, CancellationToken ct)
    {
        var entrega = await db.EntregasTurno.FirstOrDefaultAsync(e => e.Id == request.EntregaId, ct)
            ?? throw new NoEncontradoException("ENTREGA_NO_ENCONTRADA", "No existe esa entrega de turno.");
        if (entrega.FechaRecepcion is not null)
            throw new ConflictoException("TURNO_YA_RECIBIDO", "Ese turno ya se recibió.");
        entrega.RecibeUuid = usuario.PersonalUuid;
        entrega.FechaRecepcion = reloj.Ahora;
        entrega.ObservacionesRecepcion = request.Observaciones;
        await db.SaveChangesAsync(ct);
        return EntregaTurnoDto.Desde(entrega);
    }
}

/// <summary>CU 16 y 17: entregas de turno de un día.</summary>
public sealed record ConsultarEntregasTurnoQuery(DateOnly Fecha) : IRequest<IReadOnlyList<EntregaTurnoDto>>;

public sealed class ConsultarEntregasTurnoHandler(IPisoLectura db) : IRequestHandler<ConsultarEntregasTurnoQuery, IReadOnlyList<EntregaTurnoDto>>
{
    public async Task<IReadOnlyList<EntregaTurnoDto>> Handle(ConsultarEntregasTurnoQuery request, CancellationToken ct)
    {
        var lista = await db.EntregasTurno.AsNoTracking().Where(e => e.Fecha == request.Fecha).OrderBy(e => e.FechaEntrega).ToListAsync(ct);
        return lista.Select(EntregaTurnoDto.Desde).ToList();
    }
}

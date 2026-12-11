using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Agenda;

public sealed record EventoAgendaDto(
    Guid Id, string FolioHospitalizacion, string Tipo, DateTime FechaProgramada, int DuracionMinutos, string Descripcion,
    Guid? MedicoUuid, string Estado, string Habitacion, string Cama, DateTime? FechaRealizado, string? Observaciones, string? MotivoCambio);

public sealed record HorarioMedicoDto(Guid Id, Guid MedicoUuid, DateOnly Fecha, TimeOnly HoraInicio, TimeOnly HoraFin);

public sealed record AgendaMedicoDto(Guid MedicoUuid, DateOnly Fecha, IReadOnlyList<HorarioMedicoDto> Horarios, IReadOnlyList<EventoAgendaDto> Eventos);

/// <summary>Reglas que comparten los casos de uso de la agenda.</summary>
internal static class ReglasAgenda
{
    /// <summary>
    /// El médico no puede tener dos eventos que se empalmen y, si registró su horario de ese día (CU 53),
    /// el evento tiene que caer dentro de él.
    /// </summary>
    public static async Task ValidarDisponibilidadAsync(IPisoDbContext db, Guid medicoUuid, DateTime inicio, int duracionMinutos, Guid? excluirId, CancellationToken ct)
    {
        var fin = inicio.AddMinutes(duracionMinutos);
        var dia = DateOnly.FromDateTime(inicio);

        var horarios = await db.HorariosMedico.Where(h => h.MedicoUuid == medicoUuid && h.Fecha == dia).ToListAsync(ct);
        if (horarios.Count > 0 && !horarios.Any(h => TimeOnly.FromDateTime(inicio) >= h.HoraInicio && TimeOnly.FromDateTime(fin) <= h.HoraFin))
            throw new ConflictoException("FUERA_DE_HORARIO", "El evento queda fuera del horario del médico en piso.");

        var inicioDia = dia.ToDateTime(TimeOnly.MinValue);
        var eventos = await db.EventosAgenda
            .Where(e => e.ResponsableUuid == medicoUuid && e.Estado == EstadosEventoAgenda.Programado
                        && e.FechaProgramada >= inicioDia && e.FechaProgramada < inicioDia.AddDays(1) && e.Id != excluirId)
            .ToListAsync(ct);
        if (eventos.Any(e => e.FechaProgramada < fin && inicio < e.FechaProgramada.AddMinutes(e.DuracionMinutos)))
            throw new ConflictoException("AGENDA_OCUPADA", "El médico ya tiene otro evento a esa hora.");
    }

    public static async Task<EventoAgendaDto> MapearAsync(IPisoDbContext db, EventoAgenda e, CancellationToken ct)
    {
        var h = await db.Hospitalizaciones.Include(x => x.Cama).ThenInclude(c => c!.Habitacion).FirstAsync(x => x.Id == e.HospitalizacionId, ct);
        return Mapear(e, h);
    }

    public static EventoAgendaDto Mapear(EventoAgenda e, Hospitalizacion h) => new(
        e.Id, h.FolioHospitalizacion, e.Tipo, e.FechaProgramada, e.DuracionMinutos, e.Descripcion, e.ResponsableUuid, e.Estado,
        h.Cama?.Habitacion?.Numero ?? string.Empty, h.Cama?.Numero ?? string.Empty, e.FechaRealizado, e.Observaciones, e.MotivoCambio);

    public static async Task<EventoAgenda> BuscarProgramadoAsync(IPisoEscritura db, Guid id, CancellationToken ct)
    {
        var evento = await db.EventosAgenda.FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw new NoEncontradoException("EVENTO_NO_ENCONTRADO", "No existe ese evento de la agenda.");
        if (evento.Estado != EstadosEventoAgenda.Programado)
            throw new ConflictoException("EVENTO_NO_PROGRAMADO", $"El evento ya está {evento.Estado}.");
        return evento;
    }
}

/// <summary>CU 53: registrar el horario en que el médico está en el piso.</summary>
public sealed record RegistrarHorarioMedicoCommand(Guid? MedicoUuid, DateOnly Fecha, TimeOnly HoraInicio, TimeOnly HoraFin) : IRequest<HorarioMedicoDto>;

public sealed class RegistrarHorarioMedicoHandler(IPisoEscritura db, IUsuarioActual usuario) : IRequestHandler<RegistrarHorarioMedicoCommand, HorarioMedicoDto>
{
    public async Task<HorarioMedicoDto> Handle(RegistrarHorarioMedicoCommand request, CancellationToken ct)
    {
        var medico = request.MedicoUuid ?? usuario.PersonalUuid
            ?? throw new DatosInvalidosException("MEDICO_REQUERIDO", "Indica medicoUuid.");
        Busquedas.Validar(request.HoraFin > request.HoraInicio, "HORARIO_NO_VALIDO", "La hora de fin debe ser después de la de inicio.");

        var empalma = await db.HorariosMedico.AnyAsync(h => h.MedicoUuid == medico && h.Fecha == request.Fecha
            && h.HoraInicio < request.HoraFin && request.HoraInicio < h.HoraFin, ct);
        if (empalma) throw new ConflictoException("HORARIO_EMPALMADO", "Ese horario se empalma con otro del mismo médico.");

        var horario = new HorarioMedico { MedicoUuid = medico, Fecha = request.Fecha, HoraInicio = request.HoraInicio, HoraFin = request.HoraFin };
        db.HorariosMedico.Add(horario);
        await db.SaveChangesAsync(ct);
        return new HorarioMedicoDto(horario.Id, horario.MedicoUuid, horario.Fecha, horario.HoraInicio, horario.HoraFin);
    }
}

/// <summary>CU 54: programar un evento en la agenda del médico (pase de visita, procedimiento, estudio o interconsulta).</summary>
public sealed record ProgramarEventoAgendaCommand(
    string FolioHospitalizacion, string Tipo, DateTime FechaProgramada, int? DuracionMinutos, string Descripcion, Guid? MedicoUuid)
    : IRequest<EventoAgendaDto>;

public sealed class ProgramarEventoAgendaHandler(IPisoEscritura db, IUsuarioActual usuario) : IRequestHandler<ProgramarEventoAgendaCommand, EventoAgendaDto>
{
    public async Task<EventoAgendaDto> Handle(ProgramarEventoAgendaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Tipo, TiposEventoAgenda.Todos, "tipo");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Describe el evento.");
        var duracion = request.DuracionMinutos ?? 30;
        Busquedas.Validar(duracion is > 0 and <= 480, "DURACION_NO_VALIDA", "La duración va de 1 a 480 minutos.");
        var medico = request.MedicoUuid ?? usuario.PersonalUuid
            ?? throw new DatosInvalidosException("MEDICO_REQUERIDO", "Indica medicoUuid.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        await ReglasAgenda.ValidarDisponibilidadAsync(db, medico, request.FechaProgramada, duracion, null, ct);

        var evento = new EventoAgenda
        {
            HospitalizacionId = h.Id, Tipo = request.Tipo, FechaProgramada = request.FechaProgramada, DuracionMinutos = duracion,
            Descripcion = request.Descripcion, ResponsableUuid = medico, Estado = EstadosEventoAgenda.Programado
        };
        db.EventosAgenda.Add(evento);
        await db.SaveChangesAsync(ct);
        return ReglasAgenda.Mapear(evento, h);
    }
}

/// <summary>CU 44: agenda médica del piso de un día (todos los médicos). Lee de la réplica.</summary>
public sealed record ConsultarAgendaQuery(DateOnly Fecha) : IRequest<IReadOnlyList<EventoAgendaDto>>;

public sealed class ConsultarAgendaHandler(IPisoLectura db) : IRequestHandler<ConsultarAgendaQuery, IReadOnlyList<EventoAgendaDto>>
{
    public async Task<IReadOnlyList<EventoAgendaDto>> Handle(ConsultarAgendaQuery request, CancellationToken ct) =>
        await ConsultaAgenda.DelDiaAsync(db, request.Fecha, null, ct);
}

/// <summary>CU 55: agenda de un médico: su horario y sus eventos del día. Lee de la réplica.</summary>
public sealed record ConsultarAgendaMedicoQuery(Guid MedicoUuid, DateOnly Fecha) : IRequest<AgendaMedicoDto>;

public sealed class ConsultarAgendaMedicoHandler(IPisoLectura db) : IRequestHandler<ConsultarAgendaMedicoQuery, AgendaMedicoDto>
{
    public async Task<AgendaMedicoDto> Handle(ConsultarAgendaMedicoQuery request, CancellationToken ct)
    {
        var horarios = await db.HorariosMedico.AsNoTracking()
            .Where(h => h.MedicoUuid == request.MedicoUuid && h.Fecha == request.Fecha).OrderBy(h => h.HoraInicio)
            .Select(h => new HorarioMedicoDto(h.Id, h.MedicoUuid, h.Fecha, h.HoraInicio, h.HoraFin)).ToListAsync(ct);
        var eventos = await ConsultaAgenda.DelDiaAsync(db, request.Fecha, request.MedicoUuid, ct);
        return new AgendaMedicoDto(request.MedicoUuid, request.Fecha, horarios, eventos);
    }
}

internal static class ConsultaAgenda
{
    public static async Task<IReadOnlyList<EventoAgendaDto>> DelDiaAsync(IPisoDbContext db, DateOnly fecha, Guid? medico, CancellationToken ct)
    {
        var inicio = fecha.ToDateTime(TimeOnly.MinValue);
        var fin = inicio.AddDays(1);
        var filas = await (from e in db.EventosAgenda.AsNoTracking()
                           join h in db.Hospitalizaciones.AsNoTracking().Include(x => x.Cama).ThenInclude(c => c!.Habitacion)
                               on e.HospitalizacionId equals h.Id
                           where e.FechaProgramada >= inicio && e.FechaProgramada < fin && (medico == null || e.ResponsableUuid == medico)
                           orderby e.FechaProgramada
                           select new { e, h })
            .ToListAsync(ct);
        return filas.Select(f => ReglasAgenda.Mapear(f.e, f.h)).ToList();
    }
}

/// <summary>CU 56: reprogramar o cancelar un evento de la agenda (siempre con motivo).</summary>
public sealed record ModificarEventoAgendaCommand(Guid EventoId, string Accion, DateTime? NuevaFecha, string Motivo) : IRequest<EventoAgendaDto>;

public sealed class ModificarEventoAgendaHandler(IPisoEscritura db) : IRequestHandler<ModificarEventoAgendaCommand, EventoAgendaDto>
{
    public async Task<EventoAgendaDto> Handle(ModificarEventoAgendaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Accion, new[] { "REPROGRAMAR", "CANCELAR" }, "accion");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Motivo), "MOTIVO_REQUERIDO", "Indica el motivo del cambio.");
        var evento = await ReglasAgenda.BuscarProgramadoAsync(db, request.EventoId, ct);

        if (request.Accion == "REPROGRAMAR")
        {
            var nueva = request.NuevaFecha ?? throw new DatosInvalidosException("FECHA_REQUERIDA", "Indica la nueva fecha.");
            if (evento.ResponsableUuid is { } medico)
                await ReglasAgenda.ValidarDisponibilidadAsync(db, medico, nueva, evento.DuracionMinutos, evento.Id, ct);
            evento.FechaProgramada = nueva;
        }
        else
        {
            evento.Estado = EstadosEventoAgenda.Cancelado;
        }
        evento.MotivoCambio = request.Motivo;
        await db.SaveChangesAsync(ct);
        return await ReglasAgenda.MapearAsync(db, evento, ct);
    }
}

/// <summary>CU 57: registrar que el evento de la agenda se realizó.</summary>
public sealed record RegistrarEventoRealizadoCommand(Guid EventoId, string? Observaciones) : IRequest<EventoAgendaDto>;

public sealed class RegistrarEventoRealizadoHandler(IPisoEscritura db, IReloj reloj) : IRequestHandler<RegistrarEventoRealizadoCommand, EventoAgendaDto>
{
    public async Task<EventoAgendaDto> Handle(RegistrarEventoRealizadoCommand request, CancellationToken ct)
    {
        var evento = await ReglasAgenda.BuscarProgramadoAsync(db, request.EventoId, ct);
        evento.Estado = EstadosEventoAgenda.Realizado;
        evento.FechaRealizado = reloj.Ahora;
        evento.Observaciones = request.Observaciones;
        await db.SaveChangesAsync(ct);
        return await ReglasAgenda.MapearAsync(db, evento, ct);
    }
}

using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;
using PisoHospitalario.Domain.Reglas;

namespace PisoHospitalario.Application.CasosDeUso.Clinica;

/// <summary>CU 25: registrar la valoración postoperatoria y, si la hay, la complicación.</summary>
public sealed record RegistrarValoracionPostoperatoriaCommand(
    string FolioHospitalizacion, int EscalaDolor, string EstadoHerida, string NivelConciencia, bool HayComplicacion, string? DescripcionComplicacion)
    : IRequest<RegistroDto>;

public sealed class RegistrarValoracionPostoperatoriaHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarValoracionPostoperatoriaCommand, RegistroDto>
{
    public async Task<RegistroDto> Handle(RegistrarValoracionPostoperatoriaCommand request, CancellationToken ct)
    {
        Busquedas.Validar(request.EscalaDolor is >= 0 and <= 10, "DOLOR_NO_VALIDO", "La escala de dolor va de 0 a 10.");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.EstadoHerida) && !string.IsNullOrWhiteSpace(request.NivelConciencia),
            "DATOS_REQUERIDOS", "Indica el estado de la herida y el nivel de conciencia.");
        if (request.HayComplicacion)
            Busquedas.Validar(!string.IsNullOrWhiteSpace(request.DescripcionComplicacion), "COMPLICACION_REQUERIDA", "Describe la complicación.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var valoracion = new ValoracionPostoperatoria
        {
            HospitalizacionId = h.Id, PersonalUuid = usuario.PersonalUuid, Fecha = reloj.Ahora, EscalaDolor = request.EscalaDolor,
            EstadoHerida = request.EstadoHerida, NivelConciencia = request.NivelConciencia,
            HayComplicacion = request.HayComplicacion, DescripcionComplicacion = request.HayComplicacion ? request.DescripcionComplicacion : null
        };
        db.ValoracionesPostoperatorias.Add(valoracion);
        await db.SaveChangesAsync(ct);
        return new RegistroDto(valoracion.Id, valoracion.Fecha, "VALORACION_POSTOPERATORIA",
            $"Dolor {valoracion.EscalaDolor}/10, herida: {valoracion.EstadoHerida}, conciencia: {valoracion.NivelConciencia}" +
            (valoracion.HayComplicacion ? $". Complicación: {valoracion.DescripcionComplicacion}" : string.Empty));
    }
}

/// <summary>CU 26: asignar dieta al paciente.</summary>
public sealed record AsignarDietaCommand(string FolioHospitalizacion, string TipoDieta, string? Indicaciones) : IRequest<DietaDto>;

public sealed class AsignarDietaHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<AsignarDietaCommand, DietaDto>
{
    public async Task<DietaDto> Handle(AsignarDietaCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.TipoDieta), "DIETA_REQUERIDA", "Indica el tipo de dieta.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        // Solo hay una dieta activa: la anterior se cierra como modificada.
        var anteriores = await db.Dietas.Where(d => d.HospitalizacionId == h.Id && d.Estado == EstadosIndicacion.Activa).ToListAsync(ct);
        foreach (var anterior in anteriores) { anterior.Estado = EstadosIndicacion.Modificada; anterior.FechaModificacion = reloj.Ahora; }

        var dieta = new Dieta
        {
            HospitalizacionId = h.Id, MedicoUuid = usuario.PersonalUuid, TipoDieta = request.TipoDieta.Trim().ToUpperInvariant(),
            Indicaciones = request.Indicaciones, Estado = EstadosIndicacion.Activa, FechaInicio = reloj.Ahora
        };
        db.Dietas.Add(dieta);
        await db.SaveChangesAsync(ct);
        return Mapear(dieta);
    }

    internal static DietaDto Mapear(Dieta d) => new(d.Id, d.TipoDieta, d.Indicaciones, d.Estado, d.FechaInicio);
}

/// <summary>CU 27: suspender la dieta (por ejemplo, ayuno). Para cambiarla se asigna una nueva (CU 26).</summary>
public sealed record SuspenderDietaCommand(Guid DietaId) : IRequest<DietaDto>;

public sealed class SuspenderDietaHandler(IPisoEscritura db, IReloj reloj) : IRequestHandler<SuspenderDietaCommand, DietaDto>
{
    public async Task<DietaDto> Handle(SuspenderDietaCommand request, CancellationToken ct)
    {
        var dieta = await db.Dietas.FirstOrDefaultAsync(d => d.Id == request.DietaId, ct)
            ?? throw new NoEncontradoException("DIETA_NO_ENCONTRADA", "No existe esa dieta.");
        dieta.Estado = EstadosIndicacion.Suspendida;
        dieta.FechaModificacion = reloj.Ahora;
        await db.SaveChangesAsync(ct);
        return AsignarDietaHandler.Mapear(dieta);
    }
}

/// <summary>CU 26 y 27: dietas de una hospitalización.</summary>
public sealed record ConsultarDietasQuery(string FolioHospitalizacion) : IRequest<IReadOnlyList<DietaDto>>;

public sealed class ConsultarDietasHandler(IPisoLectura db) : IRequestHandler<ConsultarDietasQuery, IReadOnlyList<DietaDto>>
{
    public async Task<IReadOnlyList<DietaDto>> Handle(ConsultarDietasQuery request, CancellationToken ct)
    {
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        var lista = await db.Dietas.AsNoTracking().Where(d => d.HospitalizacionId == h.Id).OrderByDescending(d => d.FechaInicio).ToListAsync(ct);
        return lista.Select(AsignarDietaHandler.Mapear).ToList();
    }
}

/// <summary>CU 28: registrar tolerancia y consumo de alimentos.</summary>
public sealed record RegistrarConsumoAlimentoCommand(string FolioHospitalizacion, string Comida, int PorcentajeConsumido, string Tolerancia, string? Observaciones)
    : IRequest<RegistroDto>;

public sealed class RegistrarConsumoAlimentoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarConsumoAlimentoCommand, RegistroDto>
{
    public async Task<RegistroDto> Handle(RegistrarConsumoAlimentoCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Comida, new[] { "DESAYUNO", "COMIDA", "CENA", "COLACION" }, "comida");
        Busquedas.ValidarCatalogo(request.Tolerancia, new[] { "BUENA", "REGULAR", "MALA" }, "tolerancia");
        Busquedas.Validar(request.PorcentajeConsumido is >= 0 and <= 100, "PORCENTAJE_NO_VALIDO", "El porcentaje va de 0 a 100.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var consumo = new ConsumoAlimento
        {
            HospitalizacionId = h.Id, EnfermeraUuid = usuario.PersonalUuid, Fecha = reloj.Ahora, Comida = request.Comida,
            PorcentajeConsumido = request.PorcentajeConsumido, Tolerancia = request.Tolerancia, Observaciones = request.Observaciones
        };
        db.ConsumosAlimento.Add(consumo);
        await db.SaveChangesAsync(ct);
        return new RegistroDto(consumo.Id, consumo.Fecha, "CONSUMO_ALIMENTO",
            $"{consumo.Comida}: {consumo.PorcentajeConsumido}% consumido, tolerancia {consumo.Tolerancia}");
    }
}

/// <summary>CU 29 (aseo) y CU 30 (cambio de posición y movilidad).</summary>
public sealed record RegistrarCuidadoCommand(string FolioHospitalizacion, string Tipo, string? Observaciones) : IRequest<RegistroDto>;

public sealed class RegistrarCuidadoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<RegistrarCuidadoCommand, RegistroDto>
{
    public async Task<RegistroDto> Handle(RegistrarCuidadoCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Tipo, TiposCuidado.Todos, "tipo");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var cuidado = new RegistroCuidado
        {
            HospitalizacionId = h.Id, EnfermeraUuid = usuario.PersonalUuid, Fecha = reloj.Ahora, Tipo = request.Tipo, Observaciones = request.Observaciones
        };
        db.RegistrosCuidado.Add(cuidado);
        await db.SaveChangesAsync(ct);
        return new RegistroDto(cuidado.Id, cuidado.Fecha, cuidado.Tipo, cuidado.Observaciones ?? string.Empty);
    }
}

/// <summary>CU 31: evaluar riesgo de caídas (escala de Morse) o de úlceras (escala de Braden).</summary>
public sealed record EvaluarRiesgoCommand(string FolioHospitalizacion, string Tipo, int Puntaje) : IRequest<RegistroDto>;

public sealed class EvaluarRiesgoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<EvaluarRiesgoCommand, RegistroDto>
{
    public async Task<RegistroDto> Handle(EvaluarRiesgoCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Tipo, TiposRiesgo.Todos, "tipo");
        if (request.Tipo == TiposRiesgo.Caidas)
            Busquedas.Validar(request.Puntaje is >= 0 and <= 125, "PUNTAJE_NO_VALIDO", "La escala de Morse va de 0 a 125.");
        else
            Busquedas.Validar(request.Puntaje is >= 6 and <= 23, "PUNTAJE_NO_VALIDO", "La escala de Braden va de 6 a 23.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var nivel = request.Tipo == TiposRiesgo.Caidas ? ReglasRiesgo.NivelCaidas(request.Puntaje) : ReglasRiesgo.NivelUlceras(request.Puntaje);
        var evaluacion = new EvaluacionRiesgo
        {
            HospitalizacionId = h.Id, EnfermeraUuid = usuario.PersonalUuid, Fecha = reloj.Ahora, Tipo = request.Tipo, Puntaje = request.Puntaje, Nivel = nivel
        };
        db.EvaluacionesRiesgo.Add(evaluacion);
        await db.SaveChangesAsync(ct);
        return new RegistroDto(evaluacion.Id, evaluacion.Fecha, $"RIESGO_{evaluacion.Tipo}", $"Puntaje {evaluacion.Puntaje}: riesgo {evaluacion.Nivel}");
    }
}

/// <summary>CU 32: indicar un procedimiento (médico) y registrarlo como realizado.</summary>
public sealed record IndicarProcedimientoCommand(string FolioHospitalizacion, string Descripcion) : IRequest<ProcedimientoDto>;

public sealed class IndicarProcedimientoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario) : IRequestHandler<IndicarProcedimientoCommand, ProcedimientoDto>
{
    public async Task<ProcedimientoDto> Handle(IndicarProcedimientoCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Describe el procedimiento.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var procedimiento = new Procedimiento
        {
            HospitalizacionId = h.Id, Descripcion = request.Descripcion, IndicadoPorUuid = usuario.PersonalUuid, FechaIndicado = reloj.Ahora
        };
        db.Procedimientos.Add(procedimiento);
        await db.SaveChangesAsync(ct);
        return Mapear(procedimiento);
    }

    internal static ProcedimientoDto Mapear(Procedimiento p) => new(p.Id, p.Descripcion, p.FechaIndicado, p.FechaRealizado, p.Observaciones);
}

public sealed record RegistrarProcedimientoRealizadoCommand(Guid ProcedimientoId, string? Observaciones) : IRequest<ProcedimientoDto>;

public sealed class RegistrarProcedimientoRealizadoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarProcedimientoRealizadoCommand, ProcedimientoDto>
{
    public async Task<ProcedimientoDto> Handle(RegistrarProcedimientoRealizadoCommand request, CancellationToken ct)
    {
        var procedimiento = await db.Procedimientos.FirstOrDefaultAsync(p => p.Id == request.ProcedimientoId, ct)
            ?? throw new NoEncontradoException("PROCEDIMIENTO_NO_ENCONTRADO", "No existe ese procedimiento.");
        if (procedimiento.FechaRealizado is not null)
            throw new ConflictoException("PROCEDIMIENTO_YA_REALIZADO", "El procedimiento ya se registró como realizado.");
        procedimiento.RealizadoPorUuid = usuario.PersonalUuid;
        procedimiento.FechaRealizado = reloj.Ahora;
        procedimiento.Observaciones = request.Observaciones;
        await db.SaveChangesAsync(ct);
        return IndicarProcedimientoHandler.Mapear(procedimiento);
    }
}

/// <summary>CU 44: programar un evento en la agenda médica del piso (pase de visita, procedimiento o estudio).</summary>
public sealed record ProgramarEventoAgendaCommand(string FolioHospitalizacion, string Tipo, DateTime FechaProgramada, string Descripcion) : IRequest<EventoAgendaDto>;

public sealed class ProgramarEventoAgendaHandler(IPisoEscritura db, IUsuarioActual usuario) : IRequestHandler<ProgramarEventoAgendaCommand, EventoAgendaDto>
{
    public async Task<EventoAgendaDto> Handle(ProgramarEventoAgendaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Tipo, new[] { "PASE_VISITA", "PROCEDIMIENTO", "ESTUDIO" }, "tipo");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Describe el evento.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var evento = new EventoAgenda
        {
            HospitalizacionId = h.Id, Tipo = request.Tipo, FechaProgramada = request.FechaProgramada,
            Descripcion = request.Descripcion, ResponsableUuid = usuario.PersonalUuid
        };
        db.EventosAgenda.Add(evento);
        await db.SaveChangesAsync(ct);
        return new EventoAgendaDto(evento.Id, evento.Tipo, evento.FechaProgramada, evento.Descripcion,
            h.Cama?.Habitacion?.Numero ?? string.Empty, h.Cama?.Numero ?? string.Empty);
    }
}

/// <summary>CU 44: consultar la agenda médica del piso de un día.</summary>
public sealed record ConsultarAgendaQuery(DateOnly Fecha) : IRequest<IReadOnlyList<EventoAgendaDto>>;

public sealed class ConsultarAgendaHandler(IPisoLectura db) : IRequestHandler<ConsultarAgendaQuery, IReadOnlyList<EventoAgendaDto>>
{
    public async Task<IReadOnlyList<EventoAgendaDto>> Handle(ConsultarAgendaQuery request, CancellationToken ct)
    {
        var inicio = request.Fecha.ToDateTime(TimeOnly.MinValue);
        var fin = inicio.AddDays(1);
        return await (from e in db.EventosAgenda.AsNoTracking()
                      join h in db.Hospitalizaciones.AsNoTracking() on e.HospitalizacionId equals h.Id
                      where e.FechaProgramada >= inicio && e.FechaProgramada < fin
                      orderby e.FechaProgramada
                      select new EventoAgendaDto(e.Id, e.Tipo, e.FechaProgramada, e.Descripcion, h.Cama!.Habitacion!.Numero, h.Cama.Numero))
            .ToListAsync(ct);
    }
}

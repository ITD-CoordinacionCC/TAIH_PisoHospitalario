using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Clinica;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record ModificacionIndicacionAtributos(string Accion, string? NuevaDescripcion, string Justificacion);
public sealed record ProcedimientoRealizadoAtributos(string? Observaciones);

/// <summary>Atención clínica en piso: CU 10 a 15, 25 a 32 y 44.</summary>
[ApiController]
[Authorize(Roles = Roles.Clinicos)]
public sealed class ClinicaController(ISender mediator) : ControllerBase
{
    /// <summary>CU 10: registrar nota del historial clínico de piso.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/historial")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> RegistrarNota(string folio, [FromBody] Sobre<RegistrarNotaHistorialCommand> peticion, CancellationToken ct) =>
        Creado("notaHistorial", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 10: consultar el historial clínico de piso.</summary>
    [HttpGet("api/hospitalizaciones/{folio}/historial")]
    public async Task<IActionResult> Historial(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("notasHistorial", await mediator.Send(new ConsultarHistorialQuery(folio), ct)));

    /// <summary>CU 11: emitir indicación médica.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/indicaciones")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> EmitirIndicacion(string folio, [FromBody] Sobre<EmitirIndicacionCommand> peticion, CancellationToken ct) =>
        Creado("indicacion", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    [HttpGet("api/hospitalizaciones/{folio}/indicaciones")]
    public async Task<IActionResult> Indicaciones(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("indicaciones", await mediator.Send(new ConsultarIndicacionesQuery(folio), ct)));

    /// <summary>CU 12: modificar o suspender una indicación (médico o enfermera, con justificación).</summary>
    [HttpPut("api/indicaciones/{id:guid}")]
    public async Task<IActionResult> ModificarIndicacion(Guid id, [FromBody] Sobre<ModificacionIndicacionAtributos> peticion, CancellationToken ct)
    {
        var a = peticion.Atributos;
        return Ok(Respuesta.Uno("indicacion", await mediator.Send(new ModificarIndicacionCommand(id, a.Accion, a.NuevaDescripcion, a.Justificacion), ct)));
    }

    /// <summary>CU 13 y 15: monitorear signos vitales; la respuesta trae las alertas si salen fuera de rango.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/signos-vitales")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> RegistrarSignos(string folio, [FromBody] Sobre<RegistrarSignosVitalesCommand> peticion, CancellationToken ct) =>
        Creado("signoVital", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 14: gráfica de signos vitales.</summary>
    [HttpGet("api/hospitalizaciones/{folio}/signos-vitales")]
    public async Task<IActionResult> Signos(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("signosVitales", await mediator.Send(new ConsultarSignosVitalesQuery(folio), ct)));

    /// <summary>CU 25: valoración postoperatoria y complicaciones.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/valoraciones-postoperatorias")]
    public async Task<IActionResult> Valoracion(string folio, [FromBody] Sobre<RegistrarValoracionPostoperatoriaCommand> peticion, CancellationToken ct) =>
        Creado("valoracionPostoperatoria", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 26: asignar dieta (reemplaza la activa).</summary>
    [HttpPost("api/hospitalizaciones/{folio}/dietas")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> AsignarDieta(string folio, [FromBody] Sobre<AsignarDietaCommand> peticion, CancellationToken ct) =>
        Creado("dieta", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    [HttpGet("api/hospitalizaciones/{folio}/dietas")]
    public async Task<IActionResult> Dietas(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("dietas", await mediator.Send(new ConsultarDietasQuery(folio), ct)));

    /// <summary>CU 27: suspender la dieta.</summary>
    [HttpPost("api/dietas/{id:guid}/suspension")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> SuspenderDieta(Guid id, CancellationToken ct) =>
        Ok(Respuesta.Uno("dieta", await mediator.Send(new SuspenderDietaCommand(id), ct)));

    /// <summary>CU 28: tolerancia y consumo de alimentos.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/consumos-alimento")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> Consumo(string folio, [FromBody] Sobre<RegistrarConsumoAlimentoCommand> peticion, CancellationToken ct) =>
        Creado("registro", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 29 y 30: aseo, cambio de posición y movilidad.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/cuidados")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> Cuidado(string folio, [FromBody] Sobre<RegistrarCuidadoCommand> peticion, CancellationToken ct) =>
        Creado("registro", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 31: riesgo de caídas (Morse) o úlceras (Braden).</summary>
    [HttpPost("api/hospitalizaciones/{folio}/evaluaciones-riesgo")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> Riesgo(string folio, [FromBody] Sobre<EvaluarRiesgoCommand> peticion, CancellationToken ct) =>
        Creado("registro", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 32: indicar procedimiento.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/procedimientos")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> IndicarProcedimiento(string folio, [FromBody] Sobre<IndicarProcedimientoCommand> peticion, CancellationToken ct) =>
        Creado("procedimiento", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 32: registrar procedimiento realizado.</summary>
    [HttpPost("api/procedimientos/{id:guid}/realizado")]
    public async Task<IActionResult> ProcedimientoRealizado(Guid id, [FromBody] Sobre<ProcedimientoRealizadoAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("procedimiento", await mediator.Send(new RegistrarProcedimientoRealizadoCommand(id, peticion.Atributos.Observaciones), ct)));

    /// <summary>CU 44: programar en la agenda médica del piso.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/agenda")]
    public async Task<IActionResult> ProgramarAgenda(string folio, [FromBody] Sobre<ProgramarEventoAgendaCommand> peticion, CancellationToken ct) =>
        Creado("eventoAgenda", await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct));

    /// <summary>CU 44: agenda médica de un día.</summary>
    [HttpGet("api/agenda")]
    public async Task<IActionResult> Agenda([FromQuery] DateOnly fecha, CancellationToken ct) =>
        Ok(Respuesta.Lista("eventosAgenda", await mediator.Send(new ConsultarAgendaQuery(fecha), ct)));

    private ObjectResult Creado(string tipo, object atributos) => StatusCode(StatusCodes.Status201Created, Respuesta.Uno(tipo, atributos));
}

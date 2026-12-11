using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Agenda;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record ModificacionEventoAtributos(string Accion, DateTime? NuevaFecha, string Motivo);
public sealed record EventoRealizadoAtributos(string? Observaciones);

/// <summary>Agenda médica: CU 44 y CU 53 a 57.</summary>
[ApiController]
[Authorize(Roles = Roles.Todos)]
public sealed class AgendaController(ISender mediator) : ControllerBase
{
    /// <summary>CU 53: registrar el horario del médico en piso.</summary>
    [HttpPost("api/horarios-medico")]
    [Authorize(Roles = Roles.Medico + "," + Roles.Personal)]
    public async Task<IActionResult> RegistrarHorario([FromBody] Sobre<RegistrarHorarioMedicoCommand> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("horarioMedico", await mediator.Send(peticion.Atributos, ct)));

    /// <summary>CU 54: programar un evento en la agenda del médico.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/agenda")]
    [Authorize(Roles = Roles.Medico + "," + Roles.Personal)]
    public async Task<IActionResult> Programar(string folio, [FromBody] Sobre<ProgramarEventoAgendaCommand> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("eventoAgenda",
            await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct)));

    /// <summary>CU 44: agenda médica del piso de un día.</summary>
    [HttpGet("api/agenda")]
    public async Task<IActionResult> AgendaDelPiso([FromQuery] DateOnly fecha, CancellationToken ct) =>
        Ok(Respuesta.Lista("eventosAgenda", await mediator.Send(new ConsultarAgendaQuery(fecha), ct)));

    /// <summary>CU 55: agenda de un médico (horario y eventos del día).</summary>
    [HttpGet("api/agenda/medicos/{medicoUuid:guid}")]
    public async Task<IActionResult> AgendaDelMedico(Guid medicoUuid, [FromQuery] DateOnly fecha, CancellationToken ct) =>
        Ok(Respuesta.Uno("agendaMedico", await mediator.Send(new ConsultarAgendaMedicoQuery(medicoUuid, fecha), ct)));

    /// <summary>CU 56: reprogramar o cancelar un evento.</summary>
    [HttpPut("api/agenda/{id:guid}")]
    [Authorize(Roles = Roles.Medico + "," + Roles.Personal)]
    public async Task<IActionResult> Modificar(Guid id, [FromBody] Sobre<ModificacionEventoAtributos> peticion, CancellationToken ct)
    {
        var a = peticion.Atributos;
        return Ok(Respuesta.Uno("eventoAgenda", await mediator.Send(new ModificarEventoAgendaCommand(id, a.Accion, a.NuevaFecha, a.Motivo), ct)));
    }

    /// <summary>CU 57: registrar el evento como realizado.</summary>
    [HttpPost("api/agenda/{id:guid}/realizado")]
    public async Task<IActionResult> Realizado(Guid id, [FromBody] Sobre<EventoRealizadoAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("eventoAgenda", await mediator.Send(new RegistrarEventoRealizadoCommand(id, peticion.Atributos.Observaciones), ct)));
}

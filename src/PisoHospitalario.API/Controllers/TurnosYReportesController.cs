using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Reportes;
using PisoHospitalario.Application.CasosDeUso.Turnos;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record RecepcionTurnoAtributos(string? Observaciones);

/// <summary>CU 16 y 17: entrega y recepción de turno.</summary>
[ApiController]
[Route("api/entregas-turno")]
[Authorize(Roles = Roles.Enfermeria)]
public sealed class TurnosController(ISender mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Entregar([FromBody] Sobre<RegistrarEntregaTurnoCommand> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("entregaTurno", await mediator.Send(peticion.Atributos, ct)));

    [HttpPost("{id:guid}/recepcion")]
    public async Task<IActionResult> Recibir(Guid id, [FromBody] Sobre<RecepcionTurnoAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("entregaTurno", await mediator.Send(new RegistrarRecepcionTurnoCommand(id, peticion.Atributos.Observaciones), ct)));

    [HttpGet]
    public async Task<IActionResult> Consultar([FromQuery] DateOnly fecha, CancellationToken ct) =>
        Ok(Respuesta.Lista("entregasTurno", await mediator.Send(new ConsultarEntregasTurnoQuery(fecha), ct)));
}

/// <summary>CU 50 (tentativo) y CU 52. El censo (CU 51) es GET /api/hospitalizaciones?fecha=.</summary>
[ApiController]
[Route("api/reportes")]
[Authorize(Roles = Roles.Personal)]
public sealed class ReportesController(ISender mediator) : ControllerBase
{
    [HttpGet("tablero")]
    public async Task<IActionResult> Tablero(CancellationToken ct) =>
        Ok(Respuesta.Uno("tablero", await mediator.Send(new ConsultarTableroQuery(), ct)));

    [HttpGet("ocupacion")]
    public async Task<IActionResult> Ocupacion(CancellationToken ct) =>
        Ok(Respuesta.Uno("ocupacion", await mediator.Send(new ConsultarOcupacionQuery(), ct)));
}

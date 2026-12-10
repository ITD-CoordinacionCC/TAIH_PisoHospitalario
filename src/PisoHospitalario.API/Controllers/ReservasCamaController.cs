using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Application.CasosDeUso.Reservas;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record AsignacionCamaAtributos(string Cama);
public sealed record RechazoAtributos(string Motivo);

/// <summary>Solicitudes de cama: PH-1 y PH-2 (para otros módulos), y CU 2, 3 y 5 (para el personal de piso).</summary>
[ApiController]
[Route("api/reservas-cama")]
[Authorize(Roles = Roles.ExternosYPersonal)]
public sealed class ReservasCamaController(ISender mediator) : ControllerBase
{
    /// <summary>PH-1: solicitar una cama (Urgencias, Consulta Externa y Quirófano).</summary>
    [HttpPost]
    public async Task<IActionResult> Solicitar([FromBody] Sobre<SolicitarCamaCommand> peticion, CancellationToken ct)
    {
        var resultado = await mediator.Send(peticion.Atributos, ct);
        var cuerpo = Respuesta.Uno("reservaCama", resultado.Datos);
        return resultado.Creado ? StatusCode(StatusCodes.Status201Created, cuerpo) : Ok(cuerpo);
    }

    /// <summary>PH-2: consultar una solicitud de cama.</summary>
    [HttpGet("{folioReserva}")]
    public async Task<IActionResult> Consultar(string folioReserva, CancellationToken ct) =>
        Ok(Respuesta.Uno("reservaCama", await mediator.Send(new ConsultarReservaQuery(folioReserva), ct)));

    /// <summary>CU 2: solicitudes de cama por estado (por defecto, las que esperan cama).</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Listar([FromQuery] string? estado, CancellationToken ct) =>
        Ok(Respuesta.Lista("reservasCama", await mediator.Send(new ConsultarReservasQuery(estado), ct)));

    /// <summary>CU 5: asignar una cama libre.</summary>
    [HttpPost("{folioReserva}/asignacion")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Asignar(string folioReserva, [FromBody] Sobre<AsignacionCamaAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("reservaCama", await mediator.Send(new AsignarCamaCommand(folioReserva, peticion.Atributos.Cama), ct)));

    /// <summary>CU 2: rechazar la solicitud.</summary>
    [HttpPost("{folioReserva}/rechazo")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Rechazar(string folioReserva, [FromBody] Sobre<RechazoAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("reservaCama", await mediator.Send(new RechazarReservaCommand(folioReserva, peticion.Atributos.Motivo), ct)));

    /// <summary>CU 3: el paciente llegó a su cama.</summary>
    [HttpPost("{folioReserva}/ingreso")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Ingresar(string folioReserva, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("hospitalizacion", await mediator.Send(new RegistrarIngresoCommand(folioReserva), ct)));
}

/// <summary>PH-5: Quirófano entrega al paciente después de la cirugía.</summary>
[ApiController]
[Route("api/ingresos-postoperatorios")]
[Authorize(Roles = Roles.ExternosYPersonal)]
public sealed class IngresosPostoperatoriosController(ISender mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Recibir([FromBody] Sobre<RecibirIngresoPostoperatorioCommand> peticion, CancellationToken ct)
    {
        var resultado = await mediator.Send(peticion.Atributos, ct);
        var cuerpo = Respuesta.Uno("ingresoPostoperatorio", resultado.Datos);
        return resultado.Creado ? StatusCode(StatusCodes.Status201Created, cuerpo) : Ok(cuerpo);
    }
}

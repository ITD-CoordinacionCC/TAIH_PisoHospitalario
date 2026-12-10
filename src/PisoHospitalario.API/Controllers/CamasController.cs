using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Camas;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record EstadoCamaAtributos(string Estado);

/// <summary>PH-3 y CU 4, 7 y 8: camas y habitaciones.</summary>
[ApiController]
[Authorize(Roles = Roles.ExternosYPersonal)]
public sealed class CamasController(ISender mediator) : ControllerBase
{
    /// <summary>PH-3 y CU 4: mapa y disponibilidad de camas. Filtro opcional: estado.</summary>
    [HttpGet("api/camas")]
    public async Task<IActionResult> Consultar([FromQuery] string? estado, CancellationToken ct) =>
        Ok(Respuesta.Lista("camas", await mediator.Send(new ConsultarCamasQuery(estado), ct)));

    /// <summary>CU 7: cambiar el estado de una cama.</summary>
    [HttpPut("api/camas/{cama}/estado")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> CambiarEstado(string cama, [FromBody] Sobre<EstadoCamaAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("cama", await mediator.Send(new CambiarEstadoCamaCommand(cama, peticion.Atributos.Estado), ct)));

    /// <summary>CU 8: dar de baja una cama.</summary>
    [HttpDelete("api/camas/{cama}")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> DarDeBaja(string cama, CancellationToken ct)
    {
        await mediator.Send(new DarDeBajaCamaCommand(cama), ct);
        return NoContent();
    }

    /// <summary>CU 8: registrar una habitación y sus camas.</summary>
    [HttpPost("api/habitaciones")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> RegistrarHabitacion([FromBody] Sobre<RegistrarHabitacionCommand> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("habitacion", await mediator.Send(peticion.Atributos, ct)));
}

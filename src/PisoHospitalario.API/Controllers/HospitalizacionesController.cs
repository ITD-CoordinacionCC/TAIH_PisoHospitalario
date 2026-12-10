using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record TrasladoAtributos(string CamaDestino, string? Motivo);
public sealed record AsignacionEnfermeraAtributos(Guid EnfermeraUuid, string Turno, DateOnly Fecha);

/// <summary>PH-4 y la estancia del paciente: CU 6, 9 y 51.</summary>
[ApiController]
[Route("api/hospitalizaciones")]
[Authorize(Roles = Roles.Todos)]
public sealed class HospitalizacionesController(ISender mediator) : ControllerBase
{
    /// <summary>PH-4 y CU 51: censo y ubicación de un paciente. Filtros opcionales: pacienteUuid y fecha.</summary>
    [HttpGet]
    [Authorize(Roles = Roles.ExternosYPersonal + "," + Roles.Clinicos)]
    public async Task<IActionResult> Consultar([FromQuery] Guid? pacienteUuid, [FromQuery] DateOnly? fecha, CancellationToken ct) =>
        Ok(Respuesta.Lista("hospitalizaciones", await mediator.Send(new ConsultarHospitalizacionesQuery(pacienteUuid, fecha), ct)));

    /// <summary>CU 6: trasladar al paciente a otra cama.</summary>
    [HttpPost("{folio}/traslados")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> Trasladar(string folio, [FromBody] Sobre<TrasladoAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("hospitalizacion", await mediator.Send(new TrasladarPacienteCommand(folio, peticion.Atributos.CamaDestino, peticion.Atributos.Motivo), ct)));

    /// <summary>CU 9: asignar el paciente a una enfermera en un turno.</summary>
    [HttpPost("{folio}/asignaciones-enfermeria")]
    [Authorize(Roles = Roles.Personal)]
    public async Task<IActionResult> AsignarEnfermera(string folio, [FromBody] Sobre<AsignacionEnfermeraAtributos> peticion, CancellationToken ct)
    {
        var a = peticion.Atributos;
        await mediator.Send(new AsignarEnfermeraCommand(folio, a.EnfermeraUuid, a.Turno, a.Fecha), ct);
        return NoContent();
    }
}

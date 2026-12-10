using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Medicamentos;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record AdministracionAtributos(bool Aplicado, string? MotivoNoAplicado, DateTime? Fecha);

/// <summary>Medicamentos en piso: CU 18, 21, 22 y 23.</summary>
[ApiController]
[Authorize(Roles = Roles.Clinicos)]
public sealed class MedicacionController(ISender mediator) : ControllerBase
{
    /// <summary>CU 18: prescribir medicamento.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/prescripciones")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> Prescribir(string folio, [FromBody] Sobre<PrescribirMedicamentoCommand> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("prescripcion",
            await mediator.Send(peticion.Atributos with { FolioHospitalizacion = folio }, ct)));

    [HttpGet("api/hospitalizaciones/{folio}/prescripciones")]
    public async Task<IActionResult> Prescripciones(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("prescripciones", await mediator.Send(new ConsultarPrescripcionesQuery(folio), ct)));

    /// <summary>CU 21: horario de medicación entre dos horas (por ejemplo, el turno).</summary>
    [HttpGet("api/horario-medicacion")]
    public async Task<IActionResult> Horario([FromQuery] DateTime desde, [FromQuery] DateTime hasta, CancellationToken ct) =>
        Ok(Respuesta.Lista("horarioMedicacion", await mediator.Send(new ConsultarHorarioMedicacionQuery(desde, hasta), ct)));

    /// <summary>CU 22 y 23: dosis aplicada o no aplicada (con motivo).</summary>
    [HttpPost("api/prescripciones/{id:guid}/administraciones")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> Administrar(Guid id, [FromBody] Sobre<AdministracionAtributos> peticion, CancellationToken ct)
    {
        var a = peticion.Atributos;
        return StatusCode(StatusCodes.Status201Created, Respuesta.Uno("administracion",
            await mediator.Send(new RegistrarAdministracionCommand(id, a.Aplicado, a.MotivoNoAplicado, a.Fecha), ct)));
    }
}

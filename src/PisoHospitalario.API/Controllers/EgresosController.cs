using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

public sealed record AltaAtributos(string TipoAlta, string? Motivo);
public sealed record DefuncionAtributos(DateTime FechaDefuncion, string Causa);
public sealed record ResumenAltaAtributos(string Resumen, string IndicacionesCasa);
public sealed record CitaAtributos(string Especialidad, DateOnly FechaSugerida, string? Motivo);
public sealed record DocumentoAtributos(string TipoDocumento);

/// <summary>Fin de la estancia y documentos: CU 45, 46, 47, 48 y 49.</summary>
[ApiController]
[Route("api/hospitalizaciones")]
[Authorize(Roles = Roles.Todos)]
public sealed class EgresosController(ISender mediator) : ControllerBase
{
    /// <summary>CU 45: alta del paciente y aviso a Trabajo Social.</summary>
    [HttpPost("{folio}/alta")]
    public async Task<IActionResult> Alta(string folio, [FromBody] Sobre<AltaAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("egreso", await mediator.Send(new RegistrarAltaCommand(folio, peticion.Atributos.TipoAlta, peticion.Atributos.Motivo), ct)));

    /// <summary>CU 49: notificar la defunción a Trabajo Social.</summary>
    [HttpPost("{folio}/defuncion")]
    public async Task<IActionResult> Defuncion(string folio, [FromBody] Sobre<DefuncionAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("egreso", await mediator.Send(new NotificarDefuncionCommand(folio, peticion.Atributos.FechaDefuncion, peticion.Atributos.Causa), ct)));

    /// <summary>CU 46: resumen de alta e indicaciones para casa.</summary>
    [HttpPost("{folio}/resumen-alta")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> ResumenAlta(string folio, [FromBody] Sobre<ResumenAltaAtributos> peticion, CancellationToken ct) =>
        Ok(Respuesta.Uno("hospitalizacion", await mediator.Send(new GenerarResumenAltaCommand(folio, peticion.Atributos.Resumen, peticion.Atributos.IndicacionesCasa), ct)));

    /// <summary>CU 47: pedir la cita de seguimiento a Consulta Externa.</summary>
    [HttpPost("{folio}/citas-seguimiento")]
    [Authorize(Roles = Roles.Medico)]
    public async Task<IActionResult> Cita(string folio, [FromBody] Sobre<CitaAtributos> peticion, CancellationToken ct)
    {
        var a = peticion.Atributos;
        return StatusCode(StatusCodes.Status201Created, Respuesta.Uno("solicitudExterna",
            await mediator.Send(new SolicitarCitaSeguimientoCommand(folio, a.Especialidad, a.FechaSugerida, a.Motivo), ct)));
    }

    /// <summary>CU 48: mandar a Expediente el historial clínico de piso o el resumen de la estancia.</summary>
    [HttpPost("{folio}/documentos-expediente")]
    public async Task<IActionResult> Documento(string folio, [FromBody] Sobre<DocumentoAtributos> peticion, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("solicitudExterna",
            await mediator.Send(new EnviarDocumentoExpedienteCommand(folio, peticion.Atributos.TipoDocumento), ct)));

    /// <summary>Pedidos de esta hospitalización a otros módulos.</summary>
    [HttpGet("{folio}/solicitudes-externas")]
    public async Task<IActionResult> Pedidos(string folio, CancellationToken ct) =>
        Ok(Respuesta.Lista("solicitudesExternas", await mediator.Send(new ConsultarSolicitudesExternasQuery(folio, null), ct)));
}

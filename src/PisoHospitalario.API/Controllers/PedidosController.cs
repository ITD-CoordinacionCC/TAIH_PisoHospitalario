using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

/// <summary>
/// Pedidos de Piso a otros módulos: CU 19, 24, 33, 35, 37, 39, 40, 41 y 42, y su seguimiento
/// (CU 20, 34, 36, 38, 43). Si el otro módulo no responde, el pedido queda PENDIENTE.
/// </summary>
[ApiController]
[Authorize(Roles = Roles.Todos)]
public sealed class PedidosController(ISender mediator) : ControllerBase
{
    /// <summary>CU 19: medicamento o material de curación a Farmacia.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/solicitudes-medicamento")]
    [Authorize(Roles = Roles.Clinicos)]
    public Task<IActionResult> Medicamento(string folio, [FromBody] Sobre<SolicitarMedicamentoCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 24: cirugía a Quirófano.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/solicitudes-cirugia")]
    [Authorize(Roles = Roles.Medico)]
    public Task<IActionResult> Cirugia(string folio, [FromBody] Sobre<SolicitarCirugiaCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 35: estudio a Imagenología.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/solicitudes-estudio")]
    [Authorize(Roles = Roles.Medico)]
    public Task<IActionResult> Estudio(string folio, [FromBody] Sobre<SolicitarEstudioCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 37: hemoderivados a Banco de Sangre (con folioSolicitudOriginal, es un adicional).</summary>
    [HttpPost("api/hospitalizaciones/{folio}/solicitudes-sangre")]
    [Authorize(Roles = Roles.Medico)]
    public Task<IActionResult> Sangre(string folio, [FromBody] Sobre<SolicitarHemoderivadosCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 39: la enfermera confirma a Banco de Sangre las unidades recibidas.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/recepciones-sangre")]
    [Authorize(Roles = Roles.Enfermeria)]
    public Task<IActionResult> RecepcionSangre(string folio, [FromBody] Sobre<RegistrarRecepcionSangreCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 39: transfusión aplicada (folioEntrega y unidadUid capturados del comprobante).</summary>
    [HttpPost("api/hospitalizaciones/{folio}/transfusiones")]
    [Authorize(Roles = Roles.Enfermeria)]
    public async Task<IActionResult> Transfusion(string folio, [FromBody] Sobre<RegistrarTransfusionCommand> p, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("transfusion", await mediator.Send(p.Atributos with { FolioHospitalizacion = folio }, ct)));

    /// <summary>CU 40: reacción transfusional.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/reacciones-transfusionales")]
    [Authorize(Roles = Roles.Clinicos)]
    public Task<IActionResult> Reaccion(string folio, [FromBody] Sobre<ReportarReaccionTransfusionalCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 41: intervención de Trabajo Social.</summary>
    [HttpPost("api/hospitalizaciones/{folio}/solicitudes-trabajo-social")]
    [Authorize(Roles = Roles.Clinicos)]
    public Task<IActionResult> TrabajoSocial(string folio, [FromBody] Sobre<SolicitarTrabajoSocialCommand> p, CancellationToken ct) =>
        Crear(p.Atributos with { FolioHospitalizacion = folio }, ct);

    /// <summary>CU 33: insumos y equipos a Almacén.</summary>
    [HttpPost("api/solicitudes-insumos")]
    public Task<IActionResult> Insumos([FromBody] Sobre<SolicitarInsumosCommand> p, CancellationToken ct) => Crear(p.Atributos, ct);

    /// <summary>CU 42: falla de habitación o equipo a Almacén.</summary>
    [HttpPost("api/reportes-falla")]
    public Task<IActionResult> Falla([FromBody] Sobre<ReportarFallaCommand> p, CancellationToken ct) => Crear(p.Atributos, ct);

    /// <summary>CU 20, 34, 36, 38, 41, 43 y 47: preguntar al otro módulo en qué va el pedido.</summary>
    [HttpPost("api/solicitudes-externas/{folioReferencia}/actualizacion")]
    public async Task<IActionResult> Actualizar(string folioReferencia, CancellationToken ct) =>
        Ok(Respuesta.Uno("solicitudExterna", await mediator.Send(new ActualizarSolicitudExternaCommand(folioReferencia), ct)));

    /// <summary>Pedidos sin enviar (PENDIENTE) o filtrados por estado de envío.</summary>
    [HttpGet("api/solicitudes-externas")]
    public async Task<IActionResult> Listar([FromQuery] string? estadoEnvio, CancellationToken ct) =>
        Ok(Respuesta.Lista("solicitudesExternas", await mediator.Send(new ConsultarSolicitudesExternasQuery(null, estadoEnvio), ct)));

    /// <summary>Reenvía los pedidos PENDIENTES.</summary>
    [HttpPost("api/solicitudes-externas/reintentos")]
    public async Task<IActionResult> Reintentar(CancellationToken ct) =>
        Ok(Respuesta.Uno("reintento", new { enviadas = await mediator.Send(new ReintentarPendientesCommand(), ct) }));

    private async Task<IActionResult> Crear(IRequest<SolicitudExternaDto> comando, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, Respuesta.Uno("solicitudExterna", await mediator.Send(comando, ct)));
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Controllers;

/// <summary>
/// Catálogos de otros módulos que las pantallas de Piso necesitan. Las vistas solo llaman a la API de Piso,
/// y Piso llama al otro módulo desde el servidor.
/// </summary>
[ApiController]
[Route("api/catalogos-externos")]
[Authorize(Roles = Roles.Todos)]
public sealed class CatalogosExternosController(ISender mediator) : ControllerBase
{
    /// <summary>CU 9: enfermeras (Trabajo Social).</summary>
    [HttpGet("enfermeras")]
    public async Task<IActionResult> Enfermeras(CancellationToken ct)
    {
        var lista = await mediator.Send(new ConsultarEnfermerasQuery(), ct);
        return Ok(Respuesta.Uno("personal", lista));
    }

    /// <summary>CU 18: buscar medicamentos y material de curación (Farmacia).</summary>
    [HttpGet("medicamentos")]
    public Task<IActionResult> Medicamentos([FromQuery] string buscar, CancellationToken ct) =>
        Consultar(Modulos.Farmacia, $"/api/medicamentos?busqueda={Uri.EscapeDataString(buscar ?? string.Empty)}", ct);

    /// <summary>CU 18: existencias de un medicamento (Farmacia).</summary>
    [HttpGet("existencias")]
    public Task<IActionResult> Existencias([FromQuery] string claveMedicamento, CancellationToken ct) =>
        Consultar(Modulos.Farmacia, $"/api/existencias?claveMedicamento={Uri.EscapeDataString(claveMedicamento ?? string.Empty)}", ct);

    /// <summary>CU 24: procedimientos (Quirófano).</summary>
    [HttpGet("procedimientos")]
    public Task<IActionResult> Procedimientos(CancellationToken ct) => Consultar(Modulos.Quirofano, "/api/externa/v1/procedimientos", ct);

    /// <summary>CU 33: insumos y equipos (Almacén).</summary>
    [HttpGet("insumos")]
    public Task<IActionResult> Insumos([FromQuery] string q, CancellationToken ct) =>
        Consultar(Modulos.Almacen, $"/api/catalogo/insumos?q={Uri.EscapeDataString(q ?? string.Empty)}", ct);

    /// <summary>CU 35: estudios activos de Imagenología. Filtro opcional: modalidad (RX, US, CT, MR).</summary>
    [HttpGet("estudios")]
    public Task<IActionResult> Estudios([FromQuery] string? modalidad, CancellationToken ct) =>
        Consultar(Modulos.Imagenologia, modalidad is null ? "/api/catalogo/estudios" : $"/api/catalogo/estudios?modalidad={Uri.EscapeDataString(modalidad)}", ct);

    /// <summary>CU 37: disponibilidad de un componente (Banco de Sangre).</summary>
    [HttpGet("disponibilidad-sangre")]
    public Task<IActionResult> DisponibilidadSangre([FromQuery] string componente, [FromQuery] string? grupo, [FromQuery] string? rh, CancellationToken ct)
    {
        var ruta = $"/api/v1/disponibilidad?componente={Uri.EscapeDataString(componente ?? string.Empty)}";
        if (grupo is not null) ruta += $"&grupo={Uri.EscapeDataString(grupo)}";
        if (rh is not null) ruta += $"&rh={Uri.EscapeDataString(rh)}";
        return Consultar(Modulos.BancoSangre, ruta, ct);
    }

    /// <summary>CU 39: detalle de una entrega de sangre, con los UID de sus unidades (Banco de Sangre).</summary>
    [HttpGet("entregas-sangre/{folioEntrega}")]
    public Task<IActionResult> EntregaSangre(string folioEntrega, CancellationToken ct) =>
        Consultar(Modulos.BancoSangre, $"/api/v1/entregas/{Uri.EscapeDataString(folioEntrega)}", ct);

    private async Task<IActionResult> Consultar(string modulo, string ruta, CancellationToken ct) =>
        Ok(Respuesta.Uno("catalogoExterno", await mediator.Send(new ConsultarCatalogoExternoQuery(modulo, ruta), ct)));
}

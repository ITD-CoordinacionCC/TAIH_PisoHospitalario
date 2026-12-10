using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.API.Respuestas;

/// <summary>Convierte cualquier error al formato de errores del sistema: { "errors": [ { code, title, detail, status } ] }.</summary>
public sealed class ManejadorErrores(ILogger<ManejadorErrores> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        var (status, codigo, titulo, detalle) = excepcion switch
        {
            ExcepcionNegocio e => (e.Status, e.Codigo, e.Titulo, e.Message),
            BadHttpRequestException or JsonException => (400, "JSON_NO_VALIDO", "Bad Request", "El cuerpo de la petición no es un JSON válido."),
            _ => (500, "ERROR_INTERNO", "Internal Server Error", "Ocurrió un error inesperado en Piso Hospitalario.")
        };
        if (status == 500) log.LogError(excepcion, "Error no controlado");

        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(Respuesta.Error(codigo, titulo, detalle, status), ct);
        return true;
    }
}

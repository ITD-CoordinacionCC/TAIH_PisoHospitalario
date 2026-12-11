using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.Comun;

/// <summary>Datos para crear un pedido a otro módulo.</summary>
/// <param name="ConstruirCuerpo">Recibe el folio de Piso y la claveOrigen, y regresa el JSON que se manda.</param>
/// <param name="RutaConsulta">Ruta para consultar el estado; {folio} se cambia por el folio que dio el otro módulo.</param>
public sealed record NuevaSolicitudExterna(
    string Prefijo,
    string Modulo,
    string Tipo,
    string RutaEnvio,
    string? RutaConsulta,
    Func<string, Guid, object> ConstruirCuerpo,
    Guid? HospitalizacionId = null,
    Guid? PacienteUuid = null,
    Guid? CamaId = null);

public interface IServicioSolicitudesExternas
{
    Task<SolicitudExterna> CrearYEnviarAsync(NuevaSolicitudExterna datos, CancellationToken ct);
    Task<SolicitudExterna> ActualizarEstadoAsync(string folioReferencia, CancellationToken ct);
    Task<int> ReintentarPendientesAsync(CancellationToken ct);
}

/// <summary>
/// Guarda cada pedido antes de mandarlo. Si el otro módulo no responde, el pedido se queda
/// PENDIENTE y el caso de uso sigue.
/// </summary>
public sealed class ServicioSolicitudesExternas(
    IPisoEscritura db, IClienteModulos cliente, IGeneradorFolios folios, IReloj reloj) : IServicioSolicitudesExternas
{
    private static readonly string[] CamposFolio =
        { "folioSolicitud", "folioReceta", "folioDespacho", "folioRequisicion", "folioReporte", "folioDocumento", "folioCita", "folio", "idRegistro" };

    public async Task<SolicitudExterna> CrearYEnviarAsync(NuevaSolicitudExterna datos, CancellationToken ct)
    {
        var folioReferencia = await folios.SiguienteAsync(datos.Prefijo, ct);
        var claveOrigen = Guid.NewGuid();
        var cuerpo = datos.ConstruirCuerpo(folioReferencia, claveOrigen);

        var solicitud = new SolicitudExterna
        {
            FolioReferencia = folioReferencia,
            ClaveOrigen = claveOrigen,
            Modulo = datos.Modulo,
            Tipo = datos.Tipo,
            HospitalizacionId = datos.HospitalizacionId,
            PacienteUuid = datos.PacienteUuid,
            CamaId = datos.CamaId,
            RutaEnvio = datos.RutaEnvio,
            RutaConsulta = datos.RutaConsulta,
            CuerpoJson = JsonSerializer.Serialize(cuerpo, OpcionesJson.Estandar),
            FechaCreacion = reloj.Ahora
        };
        db.SolicitudesExternas.Add(solicitud);

        await EnviarAsync(solicitud, cuerpo, ct);
        await db.SaveChangesAsync(ct);
        return solicitud;
    }

    public async Task<SolicitudExterna> ActualizarEstadoAsync(string folioReferencia, CancellationToken ct)
    {
        var solicitud = await db.SolicitudesExternas.FirstOrDefaultAsync(s => s.FolioReferencia == folioReferencia, ct)
            ?? throw new NoEncontradoException("SOLICITUD_NO_ENCONTRADA", "No existe una solicitud con ese folio.");

        if (solicitud.EstadoEnvio == EstadosEnvio.Pendiente)
        {
            var cuerpo = JsonSerializer.Deserialize<JsonElement>(solicitud.CuerpoJson);
            await EnviarAsync(solicitud, cuerpo, ct);
        }

        if (solicitud.EstadoEnvio == EstadosEnvio.Enviada && solicitud.RutaConsulta is not null && solicitud.FolioExterno is not null)
        {
            var ruta = solicitud.RutaConsulta.Replace("{folio}", Uri.EscapeDataString(solicitud.FolioExterno));
            var resultado = await cliente.ConsultarAsync(solicitud.Modulo, ruta, ct);
            if (resultado.Exito)
            {
                solicitud.EstadoExterno = resultado.LeerTexto("estado") ?? solicitud.EstadoExterno;
                solicitud.UltimaRespuestaJson = resultado.Cuerpo?.GetRawText();
                solicitud.UltimoError = null;
            }
            else
            {
                // Consulta (GET) sin respuesta: el dato se muestra como "no disponible" y el caso de uso sigue.
                solicitud.UltimoError = resultado.Error ?? $"El módulo {solicitud.Modulo} respondió {resultado.Status}.";
            }
            solicitud.FechaActualizacion = reloj.Ahora;
        }

        await db.SaveChangesAsync(ct);
        return solicitud;
    }

    public async Task<int> ReintentarPendientesAsync(CancellationToken ct)
    {
        var pendientes = await db.SolicitudesExternas.Where(s => s.EstadoEnvio == EstadosEnvio.Pendiente).ToListAsync(ct);
        foreach (var solicitud in pendientes)
        {
            var cuerpo = JsonSerializer.Deserialize<JsonElement>(solicitud.CuerpoJson);
            await EnviarAsync(solicitud, cuerpo, ct);
        }
        await db.SaveChangesAsync(ct);
        return pendientes.Count(s => s.EstadoEnvio == EstadosEnvio.Enviada);
    }

    private async Task EnviarAsync(SolicitudExterna solicitud, object cuerpo, CancellationToken ct)
    {
        solicitud.Intentos++;
        solicitud.FechaActualizacion = reloj.Ahora;
        var resultado = await cliente.EnviarAsync(solicitud.Modulo, solicitud.RutaEnvio, cuerpo, ct);

        if (!resultado.Disponible)
        {
            solicitud.EstadoEnvio = EstadosEnvio.Pendiente;
            solicitud.UltimoError = resultado.Error;
            return;
        }

        solicitud.UltimaRespuestaJson = resultado.Cuerpo?.GetRawText();
        if (resultado.Exito)
        {
            solicitud.EstadoEnvio = EstadosEnvio.Enviada;
            solicitud.FolioExterno = resultado.LeerTexto(CamposFolio);
            solicitud.EstadoExterno = resultado.LeerTexto("estado");
            solicitud.UltimoError = null;
        }
        else
        {
            // 4xx: el otro módulo rechazó los datos. Se guarda con su propio error, sin copiar su JSON tal cual.
            solicitud.EstadoEnvio = EstadosEnvio.Rechazada;
            solicitud.UltimoError = $"El módulo {solicitud.Modulo} rechazó la solicitud (código {resultado.Status}).";
        }
    }
}

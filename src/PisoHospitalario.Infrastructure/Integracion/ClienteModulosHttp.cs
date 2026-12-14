using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>
/// Llamadas reales a otros módulos. Reglas: 5 segundos de espera;
/// sin conexión, 5xx o 429 = no disponible; 401 = se pide otro token y se reintenta una vez.
/// </summary>
public sealed class ClienteModulosHttp(
    IHttpClientFactory fabrica, IConfiguration configuracion, ITokenServicio tokens, ILogger<ClienteModulosHttp> log) : IClienteModulos
{
    public Task<ResultadoExterno> EnviarAsync(string modulo, string ruta, object cuerpo, CancellationToken ct) =>
        LlamarAsync(modulo, () => new HttpRequestMessage(HttpMethod.Post, ruta)
        {
            Content = JsonContent.Create(cuerpo, cuerpo.GetType(), options: OpcionesJson.Estandar)
        }, ct);

    public Task<ResultadoExterno> ConsultarAsync(string modulo, string ruta, CancellationToken ct) =>
        LlamarAsync(modulo, () => new HttpRequestMessage(HttpMethod.Get, ruta), ct);

    private async Task<ResultadoExterno> LlamarAsync(string modulo, Func<HttpRequestMessage> crear, CancellationToken ct)
    {
        var nombre = NombresModulo.PorCodigo.TryGetValue(modulo, out var n) ? n : modulo;
        var urlBase = configuracion[$"Modulos:{nombre}:UrlBase"];
        if (string.IsNullOrWhiteSpace(urlBase)) return ResultadoExterno.NoDisponible($"No hay URL configurada para {nombre}.");
        var segundos = int.TryParse(configuracion["SegundosEspera"], out var s) ? s : 5;

        for (var intento = 1; intento <= 2; intento++)
        {
            using var mensaje = crear();
            mensaje.RequestUri = new Uri(new Uri(urlBase.TrimEnd('/') + "/"), mensaje.RequestUri!.ToString().TrimStart('/'));
            // Un módulo que no usa los tokens de Seguridad (p. ej. Consulta Externa con su llave HS256) puede
            // tener su propio token en Modulos:<Nombre>:Token; si no, se usa el token de servicio de Piso.
            var tokenModulo = configuracion[$"Modulos:{nombre}:Token"];
            var token = string.IsNullOrWhiteSpace(tokenModulo)
                ? await tokens.ObtenerAsync(renovar: intento > 1, ct)
                : tokenModulo.Trim();
            if (token is not null) mensaje.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var espera = CancellationTokenSource.CreateLinkedTokenSource(ct);
            espera.CancelAfter(TimeSpan.FromSeconds(segundos));
            try
            {
                using var respuesta = await fabrica.CreateClient("modulos").SendAsync(mensaje, espera.Token);
                if (respuesta.StatusCode == HttpStatusCode.Unauthorized && intento == 1 && token is not null
                    && string.IsNullOrWhiteSpace(tokenModulo)) continue;

                var status = (int)respuesta.StatusCode;
                var texto = await respuesta.Content.ReadAsStringAsync(espera.Token);
                JsonElement? cuerpo = null;
                if (!string.IsNullOrWhiteSpace(texto))
                {
                    try { cuerpo = JsonSerializer.Deserialize<JsonElement>(texto); }
                    catch (JsonException) { /* respuesta que no es JSON */ }
                }
                var disponible = status < 500 && status != 429;
                if (!disponible) log.LogWarning("{Modulo} respondió {Status} en {Ruta}", nombre, status, mensaje.RequestUri);
                return new ResultadoExterno
                {
                    Disponible = disponible, Status = status, Cuerpo = cuerpo,
                    Error = disponible ? null : $"{nombre} respondió {status}."
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException && !ct.IsCancellationRequested)
            {
                log.LogWarning("{Modulo} no respondió: {Error}", nombre, ex.Message);
                return ResultadoExterno.NoDisponible($"{nombre} no respondió.");
            }
        }
        return ResultadoExterno.NoDisponible($"{nombre} rechazó el token.");
    }
}

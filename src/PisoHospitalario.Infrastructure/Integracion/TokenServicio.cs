using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>Token de servicio de Piso para llamar a otros módulos.</summary>
public interface ITokenServicio
{
    Task<string?> ObtenerAsync(bool renovar, CancellationToken ct);
}

/// <summary>
/// Con Modo "Ninguno" no manda token (prueba del jueves). Con Modo "Seguridad" lo pide en
/// POST {Seguridad}/api/auth/token con client_id y client_secret, y lo guarda hasta que vence.
/// </summary>
public sealed class TokenServicio(IHttpClientFactory fabrica, IConfiguration configuracion, IOptions<OpcionesCuentaServicio> opciones,
    ILogger<TokenServicio> log) : ITokenServicio
{
    private readonly SemaphoreSlim candado = new(1, 1);
    private string? token;
    private DateTime vence = DateTime.MinValue;

    public async Task<string?> ObtenerAsync(bool renovar, CancellationToken ct)
    {
        var cuenta = opciones.Value;
        if (string.Equals(cuenta.Modo, "Fijo", StringComparison.OrdinalIgnoreCase))
            return string.IsNullOrWhiteSpace(cuenta.Token) ? null : cuenta.Token.Trim();
        if (!string.Equals(cuenta.Modo, "Seguridad", StringComparison.OrdinalIgnoreCase)) return null;

        await candado.WaitAsync(ct);
        try
        {
            if (!renovar && token is not null && DateTime.UtcNow < vence) return token;

            var url = configuracion["Modulos:Seguridad:UrlBase"]?.TrimEnd('/') + "/api/auth/token";
            using var contenido = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = cuenta.ClientId, ["client_secret"] = cuenta.ClientSecret
            });
            using var respuesta = await fabrica.CreateClient("modulos").PostAsync(url, contenido, ct);
            if (!respuesta.IsSuccessStatusCode)
            {
                log.LogWarning("Seguridad no dio el token de servicio: {Status}", (int)respuesta.StatusCode);
                return null;
            }
            var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>(ct);
            var atributos = json.GetProperty("data").GetProperty("attributes");
            token = atributos.GetProperty("accessToken").GetString();
            var segundos = atributos.TryGetProperty("expiresIn", out var e) ? e.GetInt32() : 3600;
            vence = DateTime.UtcNow.AddSeconds(segundos - 60);
            return token;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException)
        {
            log.LogWarning("No se pudo pedir el token de servicio: {Error}", ex.Message);
            return null;
        }
        finally
        {
            candado.Release();
        }
    }
}

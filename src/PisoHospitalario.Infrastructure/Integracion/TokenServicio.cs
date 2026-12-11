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
/// Con Modo "Ninguno" no manda token; con "Fijo" usa el token configurado. Con Modo "Seguridad" lo pide en
/// POST {Seguridad}/connect/token (client_credentials con client_id y client_secret) y lo guarda hasta que vence.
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

            var rutaToken = configuracion["Modulos:Seguridad:RutaToken"] ?? "/connect/token";
            var url = configuracion["Modulos:Seguridad:UrlBase"]?.TrimEnd('/') + "/" + rutaToken.TrimStart('/');
            using var contenido = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials", ["client_id"] = cuenta.ClientId, ["client_secret"] = cuenta.ClientSecret
            });
            using var respuesta = await fabrica.CreateClient("modulos").PostAsync(url, contenido, ct);
            if (!respuesta.IsSuccessStatusCode)
            {
                log.LogWarning("Seguridad no dio el token de servicio: {Status}", (int)respuesta.StatusCode);
                return null;
            }
            var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>(ct);
            // Formato OAuth (access_token, expires_in); también acepta data.attributes.accessToken.
            var (valor, segundos) = LeerToken(json);
            if (string.IsNullOrWhiteSpace(valor))
            {
                log.LogWarning("Seguridad respondió sin access_token.");
                return null;
            }
            token = valor;
            vence = DateTime.UtcNow.AddSeconds(Math.Max(segundos - 60, 30));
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

    public static (string? Token, int Segundos) LeerToken(JsonElement json)
    {
        if (json.ValueKind != JsonValueKind.Object) return (null, 0);
        if (json.TryGetProperty("access_token", out var t))
            return (t.GetString(), json.TryGetProperty("expires_in", out var e) && e.TryGetInt32(out var s) ? s : 3600);
        if (json.TryGetProperty("data", out var d) && d.TryGetProperty("attributes", out var a) && a.TryGetProperty("accessToken", out var t2))
            return (t2.GetString(), a.TryGetProperty("expiresIn", out var e2) && e2.TryGetInt32(out var s2) ? s2 : 3600);
        return (null, 0);
    }
}

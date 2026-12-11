using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PisoHospitalario.API.Respuestas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.API.Seguridad;

public static class Autenticacion
{
    public const string EsquemaSinToken = "SinToken";

    /// <summary>
    /// Autenticacion:Habilitada = false → todos entran sin token (prueba de integración).
    /// Habilitada = true y Modo = "Jwks" → valida RS256 con la llave pública de Seguridad (UrlJwks).
    /// Habilitada = true y Modo = "Simetrica" → valida HS256 con la llave común (llave común).
    /// </summary>
    public static IServiceCollection AddAutenticacionPiso(this IServiceCollection services, IConfiguration configuracion)
    {
        var seccion = configuracion.GetSection("Autenticacion");
        if (!seccion.GetValue("Habilitada", false))
        {
            services.AddAuthentication(EsquemaSinToken)
                .AddScheme<AuthenticationSchemeOptions, ManejadorSinToken>(EsquemaSinToken, _ => { });
            return services;
        }

        services.AddSingleton<ProveedorJwks>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<ProveedorJwks>((o, jwks) =>
        {
            o.MapInboundClaims = false;
            o.RequireHttpsMetadata = false;
            var parametros = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = seccion["Emisor"] ?? "hospital-seguridad",
                ValidateAudience = true,
                ValidAudience = seccion["Audiencia"] ?? "hospital-api",
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                RoleClaimType = "rol",
                NameClaimType = "sub",
                ValidAlgorithms = ["RS256"],
                ClockSkew = TimeSpan.FromSeconds(30)
            };
            if (string.Equals(seccion["Modo"], "Simetrica", StringComparison.OrdinalIgnoreCase))
            {
                parametros.ValidAlgorithms = ["HS256"];
                parametros.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(seccion["Llave"]
                    ?? throw new InvalidOperationException("Falta Autenticacion:Llave (variable de entorno o secreto).")));
            }
            else
                parametros.IssuerSigningKeyResolver = (_, _, _, _) => jwks.ObtenerLlaves();
            o.TokenValidationParameters = parametros;

            // 401 y 403 con el formato de errores del sistema.
            o.Events = new JwtBearerEvents
            {
                OnChallenge = async c =>
                {
                    c.HandleResponse();
                    c.Response.StatusCode = 401;
                    await c.Response.WriteAsJsonAsync(Respuesta.Error("TOKEN_NO_VALIDO", "Unauthorized", "Falta el token o no es válido.", 401));
                },
                OnForbidden = async c =>
                {
                    c.Response.StatusCode = 403;
                    await c.Response.WriteAsJsonAsync(Respuesta.Error("SIN_PERMISO", "Forbidden", "Tu rol no tiene permiso para esta acción.", 403));
                }
            };
        });
        return services;
    }
}

/// <summary>Baja y guarda 10 minutos las llaves públicas de Seguridad (JWKS) para validar tokens RS256.</summary>
public sealed class ProveedorJwks(IHttpClientFactory fabrica, IConfiguration configuracion, ILogger<ProveedorJwks> log)
{
    private IList<SecurityKey> llaves = new List<SecurityKey>();
    private DateTime vence = DateTime.MinValue;
    private readonly Lock candado = new();

    public IEnumerable<SecurityKey> ObtenerLlaves()
    {
        lock (candado)
        {
            if (DateTime.UtcNow < vence && llaves.Count > 0) return llaves;
            var url = configuracion["Autenticacion:UrlJwks"];
            if (string.IsNullOrWhiteSpace(url)) return llaves;
            try
            {
                var json = fabrica.CreateClient("modulos").GetStringAsync(url).GetAwaiter().GetResult();
                llaves = new JsonWebKeySet(json).GetSigningKeys();
                vence = DateTime.UtcNow.AddMinutes(10);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or ArgumentException)
            {
                log.LogWarning("No se pudieron bajar las llaves de Seguridad: {Error}", ex.Message);
            }
            return llaves;
        }
    }
}

/// <summary>Sin token: deja pasar con todos los roles de Piso y SERVICIO. Solo para pruebas.</summary>
public sealed class ManejadorSinToken(IOptionsMonitor<AuthenticationSchemeOptions> opciones, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new List<Claim>
        {
            new("sub", "sin-token"), new("modulo", Modulos.PisoHospitalario),
            new("rol", Roles.Medico), new("rol", Roles.Enfermeria), new("rol", Roles.JefePiso), new("rol", Roles.Admin), new("rol", Roles.Servicio)
        };
        var identidad = new ClaimsIdentity(claims, Autenticacion.EsquemaSinToken, "sub", "rol");
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identidad), Autenticacion.EsquemaSinToken)));
    }
}

/// <summary>Persona que hace la petición: claim personalUuid del token, o el encabezado X-Personal-Uuid en pruebas sin token.</summary>
public sealed class UsuarioActualHttp(IHttpContextAccessor accesor) : IUsuarioActual
{
    public Guid? PersonalUuid
    {
        get
        {
            var contexto = accesor.HttpContext;
            var valor = contexto?.User.FindFirst("personalUuid")?.Value ?? contexto?.Request.Headers["X-Personal-Uuid"].FirstOrDefault();
            return Guid.TryParse(valor, out var id) ? id : null;
        }
    }

    public string? Modulo => accesor.HttpContext?.User.FindFirst("modulo")?.Value;
}

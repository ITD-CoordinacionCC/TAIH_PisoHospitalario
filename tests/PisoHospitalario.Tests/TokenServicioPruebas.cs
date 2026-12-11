using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PisoHospitalario.Infrastructure.Integracion;

namespace PisoHospitalario.Tests;

/// <summary>El token de servicio se pide a Seguridad con client_credentials en /connect/token.</summary>
public class TokenServicioPruebas
{
    private sealed class Manejador(string respuesta) : HttpMessageHandler
    {
        public HttpRequestMessage? Peticion;
        public string? Cuerpo;
        public int Llamadas;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Llamadas++;
            Peticion = request;
            Cuerpo = await request.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(respuesta, Encoding.UTF8, "application/json") };
        }
    }

    private sealed class Fabrica(HttpMessageHandler manejador) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(manejador, disposeHandler: false);
    }

    private static (TokenServicio servicio, Manejador manejador) Crear(string respuesta)
    {
        var manejador = new Manejador(respuesta);
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Modulos:Seguridad:UrlBase"] = "https://seguridad.prueba/" })
            .Build();
        var opciones = Options.Create(new OpcionesCuentaServicio { Modo = "Seguridad", ClientId = "piso", ClientSecret = "secreto" });
        return (new TokenServicio(new Fabrica(manejador), configuracion, opciones, NullLogger<TokenServicio>.Instance), manejador);
    }

    [Fact]
    public async Task PideElTokenConClientCredentialsYLoGuarda()
    {
        var (servicio, manejador) = Crear("""{"access_token":"abc.def.ghi","token_type":"Bearer","expires_in":3600}""");

        Assert.Equal("abc.def.ghi", await servicio.ObtenerAsync(renovar: false, default));
        Assert.Equal("abc.def.ghi", await servicio.ObtenerAsync(renovar: false, default));

        Assert.Equal(1, manejador.Llamadas);
        Assert.Equal("https://seguridad.prueba/connect/token", manejador.Peticion!.RequestUri!.ToString());
        Assert.Contains("grant_type=client_credentials", manejador.Cuerpo);
        Assert.Contains("client_id=piso", manejador.Cuerpo);
        Assert.Contains("client_secret=secreto", manejador.Cuerpo);
    }

    [Fact]
    public async Task ModoFijo_UsaElTokenConfigurado()
    {
        var opciones = Options.Create(new OpcionesCuentaServicio { Modo = "Fijo", Token = " xyz " });
        var servicio = new TokenServicio(new Fabrica(new Manejador("{}")), new ConfigurationBuilder().Build(), opciones, NullLogger<TokenServicio>.Instance);

        Assert.Equal("xyz", await servicio.ObtenerAsync(renovar: false, default));
    }
}

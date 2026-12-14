using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using PisoHospitalario.Infrastructure.Integracion;

namespace PisoHospitalario.Tests;

/// <summary>Qué token manda Piso a cada módulo.</summary>
public class ClienteModulosHttpPruebas
{
    private sealed class Manejador : HttpMessageHandler
    {
        public string? Autorizacion;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Autorizacion = request.Headers.Authorization?.ToString();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = new StringContent("""{"folio":"X-1","estado":"RECIBIDA"}""", Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class Fabrica(HttpMessageHandler manejador) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(manejador, disposeHandler: false);
    }

    private sealed class TokenSeguridad : ITokenServicio
    {
        public Task<string?> ObtenerAsync(bool renovar, CancellationToken ct) => Task.FromResult<string?>("token-seguridad");
    }

    private static (ClienteModulosHttp cliente, Manejador manejador) Crear()
    {
        var manejador = new Manejador();
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Modulos:ConsultaExterna:UrlBase"] = "http://ce.prueba",
            ["Modulos:ConsultaExterna:Token"] = "token-propio-ce",
            ["Modulos:Farmacia:UrlBase"] = "http://far.prueba"
        }).Build();
        return (new ClienteModulosHttp(new Fabrica(manejador), configuracion, new TokenSeguridad(), NullLogger<ClienteModulosHttp>.Instance), manejador);
    }

    [Fact]
    public async Task ModuloConTokenPropio_UsaEseToken()
    {
        var (cliente, manejador) = Crear();
        await cliente.EnviarAsync("CE", "/api/citas", new { }, default);
        Assert.Equal("Bearer token-propio-ce", manejador.Autorizacion);
    }

    [Fact]
    public async Task ModuloSinTokenPropio_UsaElTokenDeSeguridad()
    {
        var (cliente, manejador) = Crear();
        await cliente.EnviarAsync("FAR", "/api/recetas", new { }, default);
        Assert.Equal("Bearer token-seguridad", manejador.Autorizacion);
    }
}

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

namespace PisoHospitalario.Tests;

/// <summary>Formato de POST /api/solicitudes de Imagenología.</summary>
public class ImagenologiaPruebas
{
    [Fact]
    public async Task SolicitarEstudio_MandaModuloOrigenHosComoElToken()
    {
        var e = new Escenario();
        var hospitalizacion = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var r = await new SolicitarEstudioHandler(e.Escritura, e.Usuario, e.Solicitudes)
            .Handle(new SolicitarEstudioCommand(hospitalizacion, "RADIOGRAFIA", "Tórax PA.", null), default);

        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia);
        var a = JsonDocument.Parse(pedido.CuerpoJson!).RootElement.GetProperty("data").GetProperty("attributes");
        Assert.Equal("HOS", a.GetProperty("moduloOrigen").GetString());
        Assert.Equal(pedido.ClaveOrigen.ToString(), a.GetProperty("claveOrigen").GetString());
        Assert.Equal("RADIOGRAFIA", a.GetProperty("estudio").GetString());
    }
}

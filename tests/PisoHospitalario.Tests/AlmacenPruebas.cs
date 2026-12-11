using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Infrastructure.Integracion;
using Xunit;

namespace PisoHospitalario.Tests;

/// <summary>Formato acordado con Almacén para la requisición de insumos y el cierre de fallas.</summary>
public class AlmacenPruebas
{
    [Fact]
    public async Task SolicitarInsumos_MandaBorradorAreaYPartidasConClaveYCantidad()
    {
        var e = new Escenario();
        var configuracion = new ConfiguracionPiso("AREA-PISO-01");
        var resultado = await new SolicitarInsumosHandler(e.Escritura, configuracion, e.Solicitudes)
            .Handle(new SolicitarInsumosCommand("201-A", "URGENTE", [new PartidaInsumo("ALM-ROP-001", 4)]), default);

        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == resultado.FolioReferencia);
        var atributos = JsonDocument.Parse(pedido.CuerpoJson!).RootElement.GetProperty("data").GetProperty("attributes");

        Assert.Equal(pedido.ClaveOrigen.ToString(), atributos.GetProperty("borradorId").GetString());
        Assert.Equal("AREA-PISO-01", atributos.GetProperty("areaSolicitanteId").GetString());
        Assert.Equal(Modulos.PisoHospitalario, atributos.GetProperty("moduloOrigen").GetString());
        Assert.Equal("ALM-ROP-001", atributos.GetProperty("partidas")[0].GetProperty("clave").GetString());
        Assert.Equal(4, atributos.GetProperty("partidas")[0].GetProperty("cantidad").GetInt32());
        Assert.False(atributos.TryGetProperty("cama", out _));
        Assert.Equal("201-A", (await e.Escritura.Camas.SingleAsync(c => c.Id == pedido.CamaId)).Numero);
    }

    [Theory]
    [InlineData("{\"data\":{\"attributes\":{\"estado\":\"CERRADO\",\"equipoDisponible\":true}}}", true)]
    [InlineData("{\"data\":{\"attributes\":{\"estado\":\"CERRADO\",\"equipoDisponible\":false}}}", false)]
    [InlineData("{\"data\":{\"attributes\":{\"estado\":\"CERRADO\",\"estadoEquipo\":\"DISPONIBLE\"}}}", true)]
    [InlineData("{\"data\":{\"attributes\":{\"estado\":\"CERRADO\",\"estadoEquipo\":\"BAJA\"}}}", false)]
    [InlineData("{\"data\":{\"attributes\":{\"estado\":\"CERRADO\"}}}", false)]
    public void FallaCerrada_SoloLiberaLaCamaSiElEquipoQuedoDisponible(string respuesta, bool esperado)
    {
        Assert.Equal(esperado, RespuestaFalla.EquipoDisponible(respuesta));
    }
}

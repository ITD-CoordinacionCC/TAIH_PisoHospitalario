using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Tests;

/// <summary>Formato acordado con Farmacia: receta en /api/recetas y dosis unitaria en /api/despachos-hospitalarios.</summary>
public class FarmaciaPruebas
{
    private static readonly PartidaMedicamento[] Paracetamol = [new("MED-0104", "1 g", "INTRAVENOSA", 8, 3, 9)];

    private static async Task<(Escenario e, JsonElement atributos, string ruta)> PedirAsync(string tipoSolicitud, string? tipoReceta)
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var r = await new SolicitarMedicamentoHandler(e.Escritura, e.Usuario, e.Reloj, e.Solicitudes)
            .Handle(new SolicitarMedicamentoCommand(folio, tipoSolicitud, "7654321", null, Paracetamol, tipoReceta), default);
        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia);
        var atributos = JsonDocument.Parse(pedido.CuerpoJson!).RootElement.GetProperty("data").GetProperty("attributes");
        return (e, atributos, pedido.RutaEnvio);
    }

    [Fact]
    public async Task Receta_MandaMedicoCedulaTipoRecetaYFechaEmision()
    {
        var (e, a, ruta) = await PedirAsync("RECETA", null);

        Assert.Equal("/api/recetas", ruta);
        Assert.Equal(e.Usuario.PersonalUuid.ToString(), a.GetProperty("medicoPersonalUuid").GetString());
        Assert.Equal("7654321", a.GetProperty("cedulaMedico").GetString());
        Assert.Equal("ORDINARIA", a.GetProperty("tipoReceta").GetString());
        Assert.Equal("2026-12-10T09:00:00", a.GetProperty("fechaEmision").GetString());
        Assert.False(a.TryGetProperty("medicoSolicitanteUuid", out _));
        Assert.False(a.TryGetProperty("cedulaProfesional", out _));
    }

    [Fact]
    public async Task Receta_Resurtible_SeRespeta()
    {
        var (_, a, _) = await PedirAsync("RECETA", "RESURTIBLE");
        Assert.Equal("RESURTIBLE", a.GetProperty("tipoReceta").GetString());
    }

    [Fact]
    public async Task DosisUnitaria_VaADespachosHospitalarios()
    {
        var (_, a, ruta) = await PedirAsync("DOSIS_UNITARIA", null);
        Assert.Equal("/api/despachos-hospitalarios", ruta);
        Assert.Equal("2026-12-10T09:00:00", a.GetProperty("fechaEmision").GetString());
    }

    [Fact]
    public async Task TipoRecetaFueraDelCatalogo_Responde400()
    {
        await Assert.ThrowsAsync<DatosInvalidosException>(() => PedirAsync("RECETA", "ESPECIAL"));
    }

    [Fact]
    public async Task DosisUnitaria_MandaTipoDespachoYCamaOSala()
    {
        var (_, a, ruta) = await PedirAsync("DOSIS_UNITARIA", null);

        Assert.Equal("/api/despachos-hospitalarios", ruta);
        Assert.Equal("UNIDOSIS_SDU", a.GetProperty("tipoDespacho").GetString());
        Assert.Equal(a.GetProperty("cama").GetString(), a.GetProperty("camaOSala").GetString());
        Assert.False(string.IsNullOrEmpty(a.GetProperty("camaOSala").GetString()));
    }

    [Fact]
    public async Task Receta_NoMandaCamposDeDespacho()
    {
        var (_, a, _) = await PedirAsync("RECETA", null);

        Assert.Equal(JsonValueKind.Null, a.GetProperty("tipoDespacho").ValueKind);
        Assert.Equal(JsonValueKind.Null, a.GetProperty("camaOSala").ValueKind);
    }
}

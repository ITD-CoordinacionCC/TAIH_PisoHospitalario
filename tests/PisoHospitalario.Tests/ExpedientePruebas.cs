using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

namespace PisoHospitalario.Tests;

/// <summary>Formato confirmado por Expediente para POST /api/documentos-clinicos.</summary>
public class ExpedientePruebas
{
    private static async Task<(Escenario e, JsonElement a, string folio)> EnviarAsync(string tipoDocumento)
    {
        var e = new Escenario();
        var hospitalizacion = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var r = await new EnviarDocumentoExpedienteHandler(e.Escritura, e.Usuario, e.Reloj, e.Solicitudes)
            .Handle(new EnviarDocumentoExpedienteCommand(hospitalizacion, tipoDocumento), default);
        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia);
        var a = JsonDocument.Parse(pedido.CuerpoJson!).RootElement.GetProperty("data").GetProperty("attributes");
        return (e, a, pedido.FolioReferencia);
    }

    [Fact]
    public async Task Historial_VaComoNotaMedicaDeEvolucionConCodigoHos()
    {
        var (e, a, folio) = await EnviarAsync("HISTORIAL_CLINICO_PISO");

        Assert.Equal("HOS", a.GetProperty("moduloOrigen").GetString());
        Assert.StartsWith("HOS-DC-", folio);
        Assert.Equal(folio, a.GetProperty("folioReferencia").GetString());
        Assert.Equal("NOTA_MEDICA", a.GetProperty("tipoDocumento").GetString());
        Assert.Equal("EVOLUCION", a.GetProperty("tipoNota").GetString());
        Assert.Equal(e.Usuario.PersonalUuid.ToString(), a.GetProperty("autorPersonalUuid").GetString());
        Assert.Equal("2026-12-10T09:00:00", a.GetProperty("fechaHora").GetString());
        Assert.False(a.TryGetProperty("autorUuid", out _));
        Assert.False(a.TryGetProperty("fechaDocumento", out _));
        Assert.True(a.GetProperty("contenido").TryGetProperty("diagnosticos", out _));
    }

    [Fact]
    public async Task ResumenDeEstancia_VaSinTipoNota()
    {
        var (_, a, _) = await EnviarAsync("RESUMEN_ESTANCIA");

        Assert.Equal("NOTA_MEDICA", a.GetProperty("tipoDocumento").GetString());
        Assert.Equal(JsonValueKind.Null, a.GetProperty("tipoNota").ValueKind);
    }
}

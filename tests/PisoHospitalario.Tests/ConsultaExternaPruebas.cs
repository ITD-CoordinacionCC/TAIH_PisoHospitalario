using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Tests;

/// <summary>Cita de seguimiento en Consulta Externa (POST /api/externa/v1/solicitudes-cita).</summary>
public class ConsultaExternaPruebas
{
    [Fact]
    public async Task SolicitarCita_UsaLaRutaExternaYLaEspecialidadDelCatalogo()
    {
        var e = new Escenario();
        var hospitalizacion = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var r = await new SolicitarCitaSeguimientoHandler(e.Escritura, e.Usuario, e.Solicitudes)
            .Handle(new SolicitarCitaSeguimientoCommand(hospitalizacion, "Medicina Interna", DateOnly.FromDateTime(DateTime.Today), null), default);

        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia);
        Assert.Equal("/api/externa/v1/solicitudes-cita", pedido.RutaEnvio);
        Assert.Equal("/api/externa/v1/solicitudes-cita/{folio}", pedido.RutaConsulta);
        var a = JsonDocument.Parse(pedido.CuerpoJson!).RootElement.GetProperty("data").GetProperty("attributes");
        Assert.Equal("HOS", a.GetProperty("moduloOrigen").GetString());
        Assert.Equal("Medicina Interna", a.GetProperty("especialidad").GetString());
    }

    [Fact]
    public async Task SolicitarCita_RechazaUnaEspecialidadQueNoTieneConsultaExterna()
    {
        var e = new Escenario();
        var hospitalizacion = await ReservasCamaPruebas.InternarPacienteAsync(e);
        await Assert.ThrowsAsync<DatosInvalidosException>(() => new SolicitarCitaSeguimientoHandler(e.Escritura, e.Usuario, e.Solicitudes)
            .Handle(new SolicitarCitaSeguimientoCommand(hospitalizacion, "medicina interna", DateOnly.FromDateTime(DateTime.Today), null), default));
    }
}

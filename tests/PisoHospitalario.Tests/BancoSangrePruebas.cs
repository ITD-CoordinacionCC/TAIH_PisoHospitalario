using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Tests;

/// <summary>Formato acordado con Banco de Sangre: solicitud y recepción de unidades.</summary>
public class BancoSangrePruebas
{
    private static async Task<(Escenario e, string folioHosp, string folioSangre)> PacienteConSolicitudAsync()
    {
        var e = new Escenario();
        var folioHosp = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var sangre = await new SolicitarHemoderivadosHandler(e.Escritura, e.Solicitudes)
            .Handle(new SolicitarHemoderivadosCommand(folioHosp, ComponentesSangre.Eritrocitos, 2, "URGENTE", null), default);
        return (e, folioHosp, sangre.FolioReferencia);
    }

    [Fact]
    public async Task SolicitarHemoderivados_MandaUidPacienteYUidSolicitudOrigen()
    {
        var (e, _, folioSangre) = await PacienteConSolicitudAsync();
        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == folioSangre);
        var cuerpo = JsonDocument.Parse(pedido.CuerpoJson!).RootElement;

        Assert.Equal(pedido.ClaveOrigen.ToString(), cuerpo.GetProperty("uidSolicitudOrigen").GetString());
        Assert.Equal(pedido.PacienteUuid.ToString(), cuerpo.GetProperty("uidPaciente").GetString());
        Assert.Equal(2, cuerpo.GetProperty("cantidad").GetInt32());
    }

    [Fact]
    public async Task RecepcionSangre_MandaUnidadesRecibidasYObservacion()
    {
        var (e, folioHosp, folioSangre) = await PacienteConSolicitudAsync();
        var r = await new RegistrarRecepcionSangreHandler(e.Escritura, e.Solicitudes).Handle(new RegistrarRecepcionSangreCommand(
            folioHosp, folioSangre, "ENT-2026-000001", ["6a0c7e2e-0000-4000-8000-000000000001", " 6a0c7e2e-0000-4000-8000-000000000001 ", ""], "Falta una unidad"), default);

        var pedido = await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia);
        var cuerpo = JsonDocument.Parse(pedido.CuerpoJson!).RootElement;
        Assert.Equal("/api/v1/entregas/ENT-2026-000001/recepciones", pedido.RutaEnvio);
        Assert.Equal(pedido.ClaveOrigen.ToString(), cuerpo.GetProperty("idOperacionOrigen").GetString());
        Assert.Equal(["6a0c7e2e-0000-4000-8000-000000000001"], cuerpo.GetProperty("unidadesRecibidas").EnumerateArray().Select(u => u.GetString()));
        Assert.Equal("Falta una unidad", cuerpo.GetProperty("observacion").GetString());
        Assert.Equal(EstadosEnvio.Enviada, r.EstadoEnvio);
    }

    [Fact]
    public async Task RecepcionSangre_SinUnidades_Responde400()
    {
        var (e, folioHosp, folioSangre) = await PacienteConSolicitudAsync();
        await Assert.ThrowsAsync<DatosInvalidosException>(() => new RegistrarRecepcionSangreHandler(e.Escritura, e.Solicitudes)
            .Handle(new RegistrarRecepcionSangreCommand(folioHosp, folioSangre, "ENT-1", [], null), default));
    }

    [Fact]
    public async Task RecepcionSangre_SinObservacion_NoMandaElCampo()
    {
        var (e, folioHosp, folioSangre) = await PacienteConSolicitudAsync();
        var r = await new RegistrarRecepcionSangreHandler(e.Escritura, e.Solicitudes).Handle(new RegistrarRecepcionSangreCommand(
            folioHosp, folioSangre, "ENT-1", ["6a0c7e2e-0000-4000-8000-000000000001"], "  "), default);

        var cuerpo = JsonDocument.Parse((await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia)).CuerpoJson!).RootElement;
        Assert.False(cuerpo.TryGetProperty("observacion", out _));
        Assert.NotNull(r.FolioExterno);
    }

    [Fact]
    public async Task RecepcionSangre_UnidadQueNoEsUuid_Responde400()
    {
        var (e, folioHosp, folioSangre) = await PacienteConSolicitudAsync();
        await Assert.ThrowsAsync<DatosInvalidosException>(() => new RegistrarRecepcionSangreHandler(e.Escritura, e.Solicitudes)
            .Handle(new RegistrarRecepcionSangreCommand(folioHosp, folioSangre, "ENT-1", ["U-0001"], null), default));
    }

    [Fact]
    public async Task ReaccionTransfusional_SoloMandaLosCamposQueAceptaBancoDeSangre()
    {
        var (e, folioHosp, _) = await PacienteConSolicitudAsync();
        var r = await new ReportarReaccionTransfusionalHandler(e.Escritura, e.Solicitudes).Handle(new ReportarReaccionTransfusionalCommand(
            folioHosp, "ENT-1", null, "MODERADA", "Fiebre y escalofríos."), default);

        var cuerpo = JsonDocument.Parse((await e.Escritura.SolicitudesExternas.SingleAsync(s => s.FolioReferencia == r.FolioReferencia)).CuerpoJson!).RootElement;
        var campos = cuerpo.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();
        Assert.Equal(new[] { "descripcion", "folioEntrega", "idOperacionOrigen", "uidPaciente" }, campos);
        Assert.Equal("Gravedad MODERADA. Fiebre y escalofríos.", cuerpo.GetProperty("descripcion").GetString());
    }
}

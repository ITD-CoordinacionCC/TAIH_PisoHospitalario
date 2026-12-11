using PisoHospitalario.Application.CasosDeUso.Clinica;
using PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Tests;

/// <summary>CU 12, 13 a 15 y pedidos a otros módulos.</summary>
public class ClinicaYPedidosPruebas
{
    [Fact]
    public async Task SignosVitales_FueraDeRango_GeneranAlerta()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);

        var signo = await new RegistrarSignosVitalesHandler(e.Escritura, e.Reloj, e.Usuario).Handle(
            new RegistrarSignosVitalesCommand(folio, 150, 95, 110, 22, 38.4m, 90, 72.5m, 165, null), default);

        Assert.True(signo.FueraDeRango);
        Assert.Contains(signo.Alertas, a => a.Contains("Temperatura"));
        Assert.Contains(signo.Alertas, a => a.Contains("Saturación"));
    }

    [Fact]
    public async Task SignosVitales_Normales_SinAlerta()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);

        var signo = await new RegistrarSignosVitalesHandler(e.Escritura, e.Reloj, e.Usuario).Handle(
            new RegistrarSignosVitalesCommand(folio, 120, 80, 75, 16, 36.6m, 97, null, null, null), default);

        Assert.False(signo.FueraDeRango);
        Assert.Empty(signo.Alertas);
    }

    [Fact]
    public async Task PedidoAFarmacia_ModuloCaido_QuedaPendienteYElCasoDeUsoSigue()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        e.Cliente = new ClienteCaido();

        var pedido = await new SolicitarMedicamentoHandler(e.Escritura, e.Usuario, e.Reloj, e.Solicitudes).Handle(
            new SolicitarMedicamentoCommand(folio, "DOSIS_UNITARIA", "7654321", null,
                new[] { new PartidaMedicamento("MED-0104", "1 g", "INTRAVENOSA", 8, null, 3) }), default);

        Assert.Equal(EstadosEnvio.Pendiente, pedido.EstadoEnvio);
        Assert.StartsWith("HOS-SM-", pedido.FolioReferencia);
    }

    [Fact]
    public async Task PedidoAFarmacia_ModuloSimulado_QuedaEnviadoConSuFolio()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);

        var pedido = await new SolicitarMedicamentoHandler(e.Escritura, e.Usuario, e.Reloj, e.Solicitudes).Handle(
            new SolicitarMedicamentoCommand(folio, "MATERIAL_CURACION", null, null,
                new[] { new PartidaMedicamento("MAT-001", null, null, null, null, 10) }), default);

        Assert.Equal(EstadosEnvio.Enviada, pedido.EstadoEnvio);
        Assert.StartsWith("FAR-RX-", pedido.FolioExterno);
    }

    [Fact]
    public async Task Hemoderivados_ComponenteFueraDelCatalogoDeBancoDeSangre_Responde400()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);

        await Assert.ThrowsAsync<DatosInvalidosException>(() => new SolicitarHemoderivadosHandler(e.Escritura, e.Solicitudes)
            .Handle(new SolicitarHemoderivadosCommand(folio, "CONCENTRADO_ERITROCITARIO", 2, "URGENTE", null), default));
    }

    [Fact]
    public async Task Indicacion_SinJustificacion_NoSePuedeModificar()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var indicacion = await new EmitirIndicacionHandler(e.Escritura, e.Reloj, e.Usuario).Handle(new EmitirIndicacionCommand(folio, "Reposo"), default);

        await Assert.ThrowsAsync<DatosInvalidosException>(() => new ModificarIndicacionHandler(e.Escritura, e.Reloj, e.Usuario)
            .Handle(new ModificarIndicacionCommand(indicacion.Id, "SUSPENDER", null, ""), default));
    }
}

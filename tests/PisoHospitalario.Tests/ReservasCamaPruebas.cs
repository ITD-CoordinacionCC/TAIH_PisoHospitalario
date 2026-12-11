using PisoHospitalario.Application.CasosDeUso.Camas;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Application.CasosDeUso.Reservas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Tests;

/// <summary>PH-1 a PH-5 y CU 2, 3, 4 y 5.</summary>
public class ReservasCamaPruebas
{
    private static SolicitarCamaCommand Solicitud(string modulo = "URG", Guid? clave = null, string folio = "URG-2026-000123", string servicio = ServiciosCama.Hospitalizacion) =>
        new(modulo, clave, folio, Escenario.Paciente, servicio, new DateTime(2026, 12, 10, 10, 0, 0), null, "Neumonía", null, null);

    [Fact]
    public async Task SolicitarCama_CreaReservaSolicitadaConFolioPH()
    {
        var e = new Escenario();
        var resultado = await new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj).Handle(Solicitud(), default);

        Assert.True(resultado.Creado);
        Assert.Equal("HOS-RC-2026-000001", resultado.Datos.FolioReserva);
        Assert.Equal(EstadosReserva.Solicitada, resultado.Datos.Estado);
        Assert.Null(resultado.Datos.Cama);
    }

    [Fact]
    public async Task SolicitarCama_PedidoRepetido_RegresaElMismoFolioSinCrearOtro()
    {
        var e = new Escenario();
        var handler = new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj);
        var clave = Guid.NewGuid();

        var primero = await handler.Handle(Solicitud("QX", clave, "QX-2026-000031", ServiciosCama.RecuperacionQuirurgica), default);
        var segundo = await handler.Handle(Solicitud("QX", clave, "QX-2026-000031", ServiciosCama.RecuperacionQuirurgica), default);

        Assert.False(segundo.Creado);
        Assert.Equal(primero.Datos.FolioReserva, segundo.Datos.FolioReserva);
        Assert.Single(e.Escritura.ReservasCama);
    }

    [Fact]
    public async Task SolicitarCama_TerapiaIntensivaDeUrgencias_SeAcepta()
    {
        var e = new Escenario();
        var resultado = await new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj)
            .Handle(Solicitud(servicio: ServiciosCama.TerapiaIntensiva), default);

        Assert.True(resultado.Creado);
        Assert.Equal("TERAPIA_INTENSIVA", resultado.Datos.Servicio);
        Assert.Equal(EstadosReserva.Solicitada, resultado.Datos.Estado);
    }

    [Fact]
    public async Task SolicitarCama_ServicioNoValido_Responde400()
    {
        var e = new Escenario();
        var error = await Assert.ThrowsAsync<DatosInvalidosException>(() =>
            new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj).Handle(Solicitud(servicio: "UCI"), default));
        Assert.Equal(400, error.Status);
    }

    [Fact]
    public async Task FlujoCompleto_AsignarIngresarYConsultarUbicacion()
    {
        var e = new Escenario();
        var reserva = await new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj).Handle(Solicitud(), default);

        var asignada = await new AsignarCamaHandler(e.Escritura, e.Reloj).Handle(new AsignarCamaCommand(reserva.Datos.FolioReserva, "201-B"), default);
        Assert.Equal(EstadosReserva.Asignada, asignada.Estado);

        var hospitalizacion = await new RegistrarIngresoHandler(e.Escritura, e.Folios, e.Reloj, e.Cliente)
            .Handle(new RegistrarIngresoCommand(reserva.Datos.FolioReserva), default);
        Assert.Equal("HOS-HP-2026-000001", hospitalizacion.FolioHospitalizacion);

        // PH-4 (lee de la réplica): dónde está el paciente.
        var ubicacion = await new ConsultarHospitalizacionesHandler(e.Lectura).Handle(new ConsultarHospitalizacionesQuery(Escenario.Paciente, null), default);
        var actual = Assert.Single(ubicacion);
        Assert.Equal("201", actual.Habitacion);
        Assert.Equal("201-B", actual.Cama);

        // PH-3: la cama ya no aparece libre.
        var libres = await new ConsultarCamasHandler(e.Lectura).Handle(new ConsultarCamasQuery(EstadosCama.Libre), default);
        Assert.DoesNotContain(libres, c => c.Cama == "201-B");
    }

    [Fact]
    public async Task SolicitarCama_PacienteYaHospitalizado_Responde409()
    {
        var e = new Escenario();
        await InternarPacienteAsync(e);

        var error = await Assert.ThrowsAsync<ConflictoException>(() =>
            new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj).Handle(Solicitud("QX", Guid.NewGuid(), "QX-2026-000050"), default));
        Assert.Equal("PACIENTE_YA_HOSPITALIZADO", error.Codigo);
    }

    [Fact]
    public async Task IngresoPostoperatorio_SinReserva_RegresaAlPacienteASuCama()
    {
        var e = new Escenario();
        await InternarPacienteAsync(e);

        var resultado = await new RecibirIngresoPostoperatorioHandler(e.Escritura, e.Folios, e.Reloj).Handle(
            new RecibirIngresoPostoperatorioCommand("QX", Guid.NewGuid(), "QX-2026-000031", null, Escenario.Paciente,
                "Apendicectomía", "GENERAL", null, "Ayuno 6 horas", null), default);

        Assert.True(resultado.Creado);
        Assert.Equal("RECIBIDO", resultado.Datos.Estado);
    }

    [Fact]
    public async Task IngresoPostoperatorio_SinReservaYPacienteNoInternado_Responde404()
    {
        var e = new Escenario();
        var error = await Assert.ThrowsAsync<NoEncontradoException>(() =>
            new RecibirIngresoPostoperatorioHandler(e.Escritura, e.Folios, e.Reloj).Handle(
                new RecibirIngresoPostoperatorioCommand("QX", Guid.NewGuid(), "QX-2026-000031", null, Escenario.Paciente,
                    "Apendicectomía", null, null, null, null), default));
        Assert.Equal("PACIENTE_NO_HOSPITALIZADO", error.Codigo);
    }

    [Fact]
    public async Task IngresoPostoperatorio_ConReservaSinCama_AsignaUnaCamaLibre()
    {
        var e = new Escenario();
        var reserva = await new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj)
            .Handle(Solicitud("QX", Guid.NewGuid(), "QX-2026-000031", ServiciosCama.RecuperacionQuirurgica), default);

        await new RecibirIngresoPostoperatorioHandler(e.Escritura, e.Folios, e.Reloj).Handle(
            new RecibirIngresoPostoperatorioCommand("QX", Guid.NewGuid(), "QX-2026-000031", reserva.Datos.FolioReserva,
                Escenario.Paciente, "Apendicectomía", "GENERAL", null, null, null), default);

        var consulta = await new ConsultarReservaHandler(e.Lectura).Handle(new ConsultarReservaQuery(reserva.Datos.FolioReserva), default);
        Assert.Equal(EstadosReserva.PacienteIngresado, consulta.Estado);
        Assert.NotNull(consulta.Cama);
    }

    internal static async Task<string> InternarPacienteAsync(Escenario e)
    {
        var reserva = await new SolicitarCamaHandler(e.Escritura, e.Folios, e.Reloj).Handle(Solicitud(), default);
        await new AsignarCamaHandler(e.Escritura, e.Reloj).Handle(new AsignarCamaCommand(reserva.Datos.FolioReserva, "201-A"), default);
        var h = await new RegistrarIngresoHandler(e.Escritura, e.Folios, e.Reloj, e.Cliente)
            .Handle(new RegistrarIngresoCommand(reserva.Datos.FolioReserva), default);
        return h.FolioHospitalizacion;
    }
}

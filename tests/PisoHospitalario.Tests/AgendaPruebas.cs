using PisoHospitalario.Application.CasosDeUso.Agenda;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Tests;

/// <summary>Agenda del médico: CU 53 a 57.</summary>
public class AgendaPruebas
{
    private static readonly Guid Medico = Guid.Parse("77665544-3322-1100-aabb-ccddeeff0011");
    private static readonly DateOnly Dia = new(2026, 12, 11);

    private static ProgramarEventoAgendaCommand Evento(string folio, int hora, int minuto = 0) =>
        new(folio, TiposEventoAgenda.PaseVisita, Dia.ToDateTime(new TimeOnly(hora, minuto)), 30, "Pase de visita", Medico);

    [Fact]
    public async Task ProgramarEvento_DentroDelHorario_QuedaProgramado()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        await new RegistrarHorarioMedicoHandler(e.Escritura, e.Usuario).Handle(new RegistrarHorarioMedicoCommand(Medico, Dia, new(7, 0), new(15, 0)), default);

        var evento = await new ProgramarEventoAgendaHandler(e.Escritura, e.Usuario).Handle(Evento(folio, 9), default);

        Assert.Equal(EstadosEventoAgenda.Programado, evento.Estado);
        var agenda = await new ConsultarAgendaMedicoHandler(e.Lectura).Handle(new ConsultarAgendaMedicoQuery(Medico, Dia), default);
        Assert.Single(agenda.Horarios);
        Assert.Single(agenda.Eventos);
    }

    [Fact]
    public async Task ProgramarEvento_FueraDelHorario_Responde409()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        await new RegistrarHorarioMedicoHandler(e.Escritura, e.Usuario).Handle(new RegistrarHorarioMedicoCommand(Medico, Dia, new(7, 0), new(15, 0)), default);

        var error = await Assert.ThrowsAsync<ConflictoException>(() =>
            new ProgramarEventoAgendaHandler(e.Escritura, e.Usuario).Handle(Evento(folio, 18), default));
        Assert.Equal("FUERA_DE_HORARIO", error.Codigo);
    }

    [Fact]
    public async Task ProgramarEvento_QueSeEmpalma_Responde409()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var handler = new ProgramarEventoAgendaHandler(e.Escritura, e.Usuario);
        await handler.Handle(Evento(folio, 9), default);

        var error = await Assert.ThrowsAsync<ConflictoException>(() => handler.Handle(Evento(folio, 9, 15), default));
        Assert.Equal("AGENDA_OCUPADA", error.Codigo);
    }

    [Fact]
    public async Task ReprogramarCancelarYRealizar_CambianElEstado()
    {
        var e = new Escenario();
        var folio = await ReservasCamaPruebas.InternarPacienteAsync(e);
        var programar = new ProgramarEventoAgendaHandler(e.Escritura, e.Usuario);
        var modificar = new ModificarEventoAgendaHandler(e.Escritura);

        var primero = await programar.Handle(Evento(folio, 9), default);
        var reprogramado = await modificar.Handle(new ModificarEventoAgendaCommand(primero.Id, "REPROGRAMAR", Dia.ToDateTime(new TimeOnly(11, 0)), "Urgencia en otra cama"), default);
        Assert.Equal(11, reprogramado.FechaProgramada.Hour);

        var realizado = await new RegistrarEventoRealizadoHandler(e.Escritura, e.Reloj).Handle(new RegistrarEventoRealizadoCommand(primero.Id, "Sin cambios"), default);
        Assert.Equal(EstadosEventoAgenda.Realizado, realizado.Estado);

        var segundo = await programar.Handle(Evento(folio, 12), default);
        var cancelado = await modificar.Handle(new ModificarEventoAgendaCommand(segundo.Id, "CANCELAR", null, "Paciente en estudio"), default);
        Assert.Equal(EstadosEventoAgenda.Cancelado, cancelado.Estado);
    }
}

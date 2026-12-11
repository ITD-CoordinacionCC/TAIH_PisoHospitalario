import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Catalogos, conSegundos, hoy } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { AgendaMedico, EventoAgenda, Hospitalizacion } from '../../core/modelos';
import { UsuarioService } from '../../core/usuario.service';

/** CU 44 y 53 a 57: agenda médica del piso, horario del médico y eventos (programar, reprogramar, cancelar, realizado). */
@Component({
  selector: 'app-agenda',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './agenda.component.html'
})
export class AgendaComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly usuario = inject(UsuarioService).usuario();

  protected readonly tipos = Catalogos.tiposEvento;
  protected readonly eventos = signal<EventoAgenda[]>([]);
  protected readonly pacientes = signal<Hospitalizacion[]>([]);
  protected readonly agendaMedico = signal<AgendaMedico | null>(null);

  protected fecha = hoy();
  protected medicoUuid = this.usuario?.personalUuid ?? '';
  protected horario = { fecha: hoy(), horaInicio: '08:00', horaFin: '14:00' };
  protected evento = { folio: '', tipo: 'PASE_VISITA', fechaProgramada: `${hoy()}T09:00`, duracionMinutos: 30, descripcion: '' };

  async ngOnInit(): Promise<void> {
    this.pacientes.set(await this.api.get<Hospitalizacion[]>('/api/hospitalizaciones'));
    await this.cargar();
  }

  protected async cargar(): Promise<void> {
    this.eventos.set(await this.api.get<EventoAgenda[]>('/api/agenda', { fecha: this.fecha }));
  }

  protected async registrarHorario(): Promise<void> {
    await this.api.post('/api/horarios-medico', 'horarioMedico', {
      medicoUuid: this.medicoUuid || null,
      fecha: this.horario.fecha,
      horaInicio: `${this.horario.horaInicio}:00`,
      horaFin: `${this.horario.horaFin}:00`
    }, 'Horario registrado');
  }

  protected async programar(): Promise<void> {
    await this.api.post(`/api/hospitalizaciones/${this.evento.folio}/agenda`, 'eventoAgenda', {
      tipo: this.evento.tipo,
      fechaProgramada: conSegundos(this.evento.fechaProgramada),
      duracionMinutos: this.evento.duracionMinutos,
      descripcion: this.evento.descripcion,
      medicoUuid: this.medicoUuid || null
    }, 'Evento programado');
    this.fecha = this.evento.fechaProgramada.slice(0, 10);
    this.evento.descripcion = '';
    await this.cargar();
  }

  protected async consultarMedico(): Promise<void> {
    this.agendaMedico.set(await this.api.get<AgendaMedico>(`/api/agenda/medicos/${this.medicoUuid}`, { fecha: this.fecha }));
  }

  protected async reprogramar(e: EventoAgenda): Promise<void> {
    const nueva = prompt('Nueva fecha y hora (aaaa-mm-ddThh:mm):', e.fechaProgramada.slice(0, 16));
    if (!nueva) return;
    const motivo = prompt('Motivo:');
    if (!motivo) return;
    await this.api.put(`/api/agenda/${e.id}`, 'modificacionEvento', { accion: 'REPROGRAMAR', nuevaFecha: conSegundos(nueva), motivo }, 'Evento reprogramado');
    await this.cargar();
  }

  protected async cancelar(e: EventoAgenda): Promise<void> {
    const motivo = prompt('¿Por qué se cancela?');
    if (!motivo) return;
    await this.api.put(`/api/agenda/${e.id}`, 'modificacionEvento', { accion: 'CANCELAR', motivo }, 'Evento cancelado');
    await this.cargar();
  }

  protected async realizado(e: EventoAgenda): Promise<void> {
    const observaciones = prompt('Observaciones (opcional):') ?? undefined;
    await this.api.post(`/api/agenda/${e.id}/realizado`, 'eventoRealizado', { observaciones }, 'Evento realizado');
    await this.cargar();
  }
}

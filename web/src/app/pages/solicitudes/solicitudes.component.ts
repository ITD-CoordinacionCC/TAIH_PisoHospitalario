import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Catalogos, ahoraLocal, conSegundos } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Cama, Hospitalizacion, ReservaCama } from '../../core/modelos';

/** CU 2, 3 y 5: solicitudes de cama que mandan Urgencias, Consulta Externa y Quirófano; asignar, rechazar e ingresar. */
@Component({
  selector: 'app-solicitudes',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './solicitudes.component.html'
})
export class SolicitudesComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);

  protected readonly catalogos = Catalogos;
  protected readonly estados = ['SOLICITADA', 'ASIGNADA', 'PACIENTE_INGRESADO', 'RECHAZADA'];
  protected readonly estado = signal('SOLICITADA');
  protected readonly reservas = signal<ReservaCama[]>([]);
  protected readonly libres = signal<Cama[]>([]);
  protected readonly mostrarNueva = signal(false);

  protected camaElegida: Record<string, string> = {};
  protected nueva = this.vacia();

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    const [reservas, libres] = await Promise.all([
      this.api.get<ReservaCama[]>('/api/reservas-cama', { estado: this.estado() }),
      this.api.get<Cama[]>('/api/camas', { estado: 'LIBRE' })
    ]);
    this.reservas.set(reservas);
    this.libres.set(libres);
  }

  protected cambiarEstado(estado: string): void {
    this.estado.set(estado);
    this.cargar();
  }

  protected async asignar(r: ReservaCama): Promise<void> {
    const cama = this.camaElegida[r.folioReserva];
    if (!cama) return;
    await this.api.post(`/api/reservas-cama/${r.folioReserva}/asignacion`, 'asignacionCama', { cama }, `Cama ${cama} asignada a ${r.folioReserva}`);
    await this.cargar();
  }

  protected async rechazar(r: ReservaCama): Promise<void> {
    const motivo = prompt('Motivo del rechazo:');
    if (!motivo) return;
    await this.api.post(`/api/reservas-cama/${r.folioReserva}/rechazo`, 'rechazo', { motivo }, `Solicitud ${r.folioReserva} rechazada`);
    await this.cargar();
  }

  protected async ingresar(r: ReservaCama): Promise<void> {
    const h = await this.api.post<Hospitalizacion>(`/api/reservas-cama/${r.folioReserva}/ingreso`, 'ingreso', {}, 'Paciente ingresado al piso');
    this.router.navigate(['/pacientes', h.folioHospitalizacion]);
  }

  /** Para la demostración: registra una solicitud como si la mandara otro módulo. */
  protected async crear(): Promise<void> {
    await this.api.post('/api/reservas-cama', 'reservaCama', {
      ...this.nueva,
      claveOrigen: crypto.randomUUID(),
      fechaIngresoEstimada: conSegundos(this.nueva.fechaIngresoEstimada)
    }, 'Solicitud de cama registrada');
    this.nueva = this.vacia();
    this.mostrarNueva.set(false);
    this.cambiarEstado('SOLICITADA');
  }

  private vacia() {
    return {
      moduloOrigen: 'URG',
      folioReferencia: `URG-${new Date().getFullYear()}-${String(Math.floor(Math.random() * 999999)).padStart(6, '0')}`,
      pacienteUuid: crypto.randomUUID(),
      servicio: 'HOSPITALIZACION',
      fechaIngresoEstimada: ahoraLocal().slice(0, 16),
      diagnosticoIngreso: '',
      motivo: '',
      prioridad: 'NORMAL'
    };
  }
}

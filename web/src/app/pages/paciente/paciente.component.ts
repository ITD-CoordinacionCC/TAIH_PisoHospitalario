import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Hospitalizacion } from '../../core/modelos';

/** Expediente de piso de un paciente hospitalizado, con una pestaña por tipo de atención. */
@Component({
  selector: 'app-paciente',
  imports: [DatePipe, RouterLink, RouterLinkActive, RouterOutlet, EtiquetaPipe],
  templateUrl: './paciente.component.html'
})
export class PacienteComponent {
  private readonly api = inject(ApiService);

  /** Folio de hospitalización de la ruta pacientes/:folio. */
  readonly folio = input.required<string>();
  protected readonly hospitalizacion = signal<Hospitalizacion | null>(null);

  protected readonly pestanas = [
    { ruta: 'historial', texto: 'Historial' },
    { ruta: 'indicaciones', texto: 'Indicaciones' },
    { ruta: 'signos', texto: 'Signos vitales' },
    { ruta: 'medicamentos', texto: 'Medicamentos' },
    { ruta: 'cuidados', texto: 'Cuidados y dieta' },
    { ruta: 'pedidos-modulos', texto: 'Pedidos a módulos' },
    { ruta: 'egreso', texto: 'Estancia y egreso' }
  ];

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    const lista = await this.api.get<Hospitalizacion[]>('/api/hospitalizaciones');
    this.hospitalizacion.set(lista.find((h) => h.folioHospitalizacion === folio) ?? null);
  }
}

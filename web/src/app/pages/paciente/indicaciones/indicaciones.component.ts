import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { EtiquetaPipe } from '../../../core/etiqueta.pipe';
import { Indicacion, Procedimiento } from '../../../core/modelos';

/** CU 11 y 12: indicaciones médicas; CU 32: procedimientos indicados y realizados. */
@Component({
  selector: 'app-indicaciones',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './indicaciones.component.html'
})
export class IndicacionesComponent {
  private readonly api = inject(ApiService);
  readonly folio = input.required<string>();
  protected readonly indicaciones = signal<Indicacion[]>([]);
  protected readonly procedimientos = signal<Procedimiento[]>([]);

  protected descripcion = '';
  protected procedimiento = '';

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    this.indicaciones.set(await this.api.get<Indicacion[]>(`/api/hospitalizaciones/${folio}/indicaciones`));
  }

  protected async emitir(): Promise<void> {
    await this.api.post(`/api/hospitalizaciones/${this.folio()}/indicaciones`, 'indicacion', { descripcion: this.descripcion }, 'Indicación emitida');
    this.descripcion = '';
    await this.cargar(this.folio());
  }

  protected async modificar(i: Indicacion): Promise<void> {
    const nuevaDescripcion = prompt('Nueva indicación:', i.descripcion);
    if (!nuevaDescripcion) return;
    const justificacion = prompt('Justificación del cambio:');
    if (!justificacion) return;
    await this.api.put(`/api/indicaciones/${i.id}`, 'modificacionIndicacion', { accion: 'MODIFICAR', nuevaDescripcion, justificacion }, 'Indicación modificada');
    await this.cargar(this.folio());
  }

  protected async suspender(i: Indicacion): Promise<void> {
    const justificacion = prompt('¿Por qué se suspende?');
    if (!justificacion) return;
    await this.api.put(`/api/indicaciones/${i.id}`, 'modificacionIndicacion', { accion: 'SUSPENDER', justificacion }, 'Indicación suspendida');
    await this.cargar(this.folio());
  }

  protected async indicarProcedimiento(): Promise<void> {
    const p = await this.api.post<Procedimiento>(`/api/hospitalizaciones/${this.folio()}/procedimientos`, 'procedimiento',
      { descripcion: this.procedimiento }, 'Procedimiento indicado');
    this.procedimientos.update((l) => [p, ...l]);
    this.procedimiento = '';
  }

  protected async realizado(p: Procedimiento): Promise<void> {
    const observaciones = prompt('Observaciones (opcional):') ?? undefined;
    const r = await this.api.post<Procedimiento>(`/api/procedimientos/${p.id}/realizado`, 'procedimientoRealizado', { observaciones }, 'Procedimiento registrado');
    this.procedimientos.update((l) => l.map((x) => (x.id === r.id ? r : x)));
  }
}

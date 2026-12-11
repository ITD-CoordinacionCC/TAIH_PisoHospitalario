import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { Diagnostico, NotaHistorial } from '../../../core/modelos';

/** CU 10: historial clínico de piso (notas de evolución y diagnósticos). */
@Component({
  selector: 'app-historial',
  imports: [DatePipe, FormsModule],
  templateUrl: './historial.component.html'
})
export class HistorialComponent {
  private readonly api = inject(ApiService);
  readonly folio = input.required<string>();
  protected readonly notas = signal<NotaHistorial[]>([]);

  protected evolucion = '';
  protected diagnosticos: Diagnostico[] = [];
  protected dx: Diagnostico = this.dxVacio();

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    this.notas.set(await this.api.get<NotaHistorial[]>(`/api/hospitalizaciones/${folio}/historial`));
  }

  protected agregarDiagnostico(): void {
    if (!this.dx.codigoCie10 || !this.dx.descripcion) return;
    this.diagnosticos = [...this.diagnosticos, this.dx];
    this.dx = this.dxVacio();
  }

  protected quitar(i: number): void {
    this.diagnosticos = this.diagnosticos.filter((_, j) => j !== i);
  }

  protected async guardar(): Promise<void> {
    await this.api.post(`/api/hospitalizaciones/${this.folio()}/historial`, 'notaHistorial',
      { evolucion: this.evolucion, diagnosticos: this.diagnosticos }, 'Nota registrada');
    this.evolucion = '';
    this.diagnosticos = [];
    await this.cargar(this.folio());
  }

  private dxVacio(): Diagnostico {
    return { codigoCie10: '', descripcion: '', tipo: 'PRINCIPAL', certeza: 'PRESUNTIVO' };
  }
}

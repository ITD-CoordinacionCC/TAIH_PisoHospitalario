import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Catalogos } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Cama } from '../../core/modelos';

/** CU 4, 7 y 8: mapa de camas, cambio de estado y registro de habitaciones. */
@Component({
  selector: 'app-camas',
  imports: [FormsModule, EtiquetaPipe],
  templateUrl: './camas.component.html',
  styleUrl: './camas.component.css'
})
export class CamasComponent implements OnInit {
  private readonly api = inject(ApiService);

  protected readonly estados = Catalogos.estadosCama;
  protected readonly camas = signal<Cama[]>([]);
  protected readonly filtro = signal('');
  protected readonly habitaciones = computed(() => {
    const grupos = new Map<string, Cama[]>();
    for (const c of this.camas()) {
      if (this.filtro() && c.estado !== this.filtro()) continue;
      grupos.set(c.habitacion, [...(grupos.get(c.habitacion) ?? []), c]);
    }
    return [...grupos.entries()].map(([habitacion, camas]) => ({ habitacion, camas }));
  });

  protected nueva = { habitacion: '', camas: '' };

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    this.camas.set(await this.api.get<Cama[]>('/api/camas'));
  }

  protected contar(estado: string): number {
    return this.camas().filter((c) => c.estado === estado).length;
  }

  protected async cambiarEstado(cama: Cama, estado: string): Promise<void> {
    try {
      await this.api.put(`/api/camas/${encodeURIComponent(cama.cama)}/estado`, 'estadoCama', { estado }, `Cama ${cama.cama}: ${estado}`);
    } finally {
      await this.cargar();
    }
  }

  protected async darDeBaja(cama: Cama): Promise<void> {
    if (!confirm(`¿Dar de baja la cama ${cama.cama}?`)) return;
    await this.api.delete(`/api/camas/${encodeURIComponent(cama.cama)}`, `Cama ${cama.cama} dada de baja`);
    await this.cargar();
  }

  protected async registrarHabitacion(): Promise<void> {
    const camas = this.nueva.camas.split(',').map((c) => c.trim()).filter((c) => c);
    await this.api.post('/api/habitaciones', 'habitacion', { habitacion: this.nueva.habitacion.trim(), camas },
      `Habitación ${this.nueva.habitacion} registrada`);
    this.nueva = { habitacion: '', camas: '' };
    await this.cargar();
  }
}

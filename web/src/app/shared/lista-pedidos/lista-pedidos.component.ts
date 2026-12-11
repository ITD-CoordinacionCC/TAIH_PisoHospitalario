import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe, JsonPipe } from '@angular/common';
import { ApiService } from '../../core/api.service';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { SolicitudExterna } from '../../core/modelos';

/**
 * Pedidos que Piso mandó a otros módulos y su estado (CU 20, 34, 36, 38, 41, 43 y 47).
 * "Consultar estado" le pregunta al otro módulo con su GET (el que pide, pregunta).
 */
@Component({
  selector: 'app-lista-pedidos',
  imports: [DatePipe, JsonPipe, EtiquetaPipe],
  templateUrl: './lista-pedidos.component.html'
})
export class ListaPedidosComponent {
  private readonly api = inject(ApiService);

  /** Folio de hospitalización; sin folio muestra todos los pedidos del piso. */
  readonly folio = input<string | null>(null);
  /** Cambia este número para volver a cargar la lista. */
  readonly recarga = input(0);

  protected readonly pedidos = signal<SolicitudExterna[]>([]);
  protected readonly abierto = signal<string | null>(null);

  constructor() {
    effect(() => {
      this.recarga();
      this.cargar(this.folio());
    });
  }

  async cargar(folio: string | null = this.folio()): Promise<void> {
    this.pedidos.set(folio
      ? await this.api.get<SolicitudExterna[]>(`/api/hospitalizaciones/${folio}/solicitudes-externas`)
      : await this.api.get<SolicitudExterna[]>('/api/solicitudes-externas'));
  }

  protected async actualizar(p: SolicitudExterna): Promise<void> {
    const nuevo = await this.api.post<SolicitudExterna>(`/api/solicitudes-externas/${p.folioReferencia}/actualizacion`, 'actualizacion', {});
    this.pedidos.update((l) => l.map((x) => (x.folioReferencia === nuevo.folioReferencia ? nuevo : x)));
    this.abierto.set(nuevo.folioReferencia);
  }

  protected alternar(folio: string): void {
    this.abierto.set(this.abierto() === folio ? null : folio);
  }
}

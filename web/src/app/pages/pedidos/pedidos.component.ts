import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Catalogos } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Cama, CatalogoExterno, SolicitudExterna, elementosExternos } from '../../core/modelos';
import { ListaPedidosComponent } from '../../shared/lista-pedidos/lista-pedidos.component';

/** CU 33 y 34: insumos y equipos a Almacén. CU 42 y 43: fallas de equipo. Seguimiento y reintento de todos los pedidos. */
@Component({
  selector: 'app-pedidos',
  imports: [FormsModule, EtiquetaPipe, ListaPedidosComponent],
  templateUrl: './pedidos.component.html'
})
export class PedidosComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly prioridades = Catalogos.prioridades;
  protected readonly camas = signal<Cama[]>([]);
  protected readonly articulos = signal<Record<string, unknown>[]>([]);
  protected readonly recarga = signal(0);

  protected buscar = '';
  protected insumos = { cama: '', prioridad: 'NORMAL', partidas: [{ claveArticulo: '', cantidadSolicitada: 1 }] };
  protected falla = { cama: '', equipo: '', numeroInventario: '', folioEntrega: '', descripcion: '', prioridad: 'NORMAL' };

  async ngOnInit(): Promise<void> {
    this.camas.set(await this.api.get<Cama[]>('/api/camas'));
  }

  protected async buscarArticulo(): Promise<void> {
    this.articulos.set(elementosExternos((await this.api.get<CatalogoExterno>('/api/catalogos-externos/insumos', { q: this.buscar })).datos));
  }

  protected usarArticulo(a: Record<string, unknown>): void {
    const vacia = this.insumos.partidas.find((p) => !p.claveArticulo);
    if (vacia) vacia.claveArticulo = String(a['clave'] ?? '');
    else this.insumos.partidas.push({ claveArticulo: String(a['clave'] ?? ''), cantidadSolicitada: 1 });
  }

  protected agregarPartida(): void {
    this.insumos.partidas.push({ claveArticulo: '', cantidadSolicitada: 1 });
  }

  protected async pedirInsumos(): Promise<void> {
    const r = await this.api.post<SolicitudExterna>('/api/solicitudes-insumos', 'solicitudInsumos', {
      ...this.insumos,
      cama: this.insumos.cama || null,
      partidas: this.insumos.partidas.filter((p) => p.claveArticulo)
    });
    this.avisar(r);
    this.insumos = { cama: '', prioridad: 'NORMAL', partidas: [{ claveArticulo: '', cantidadSolicitada: 1 }] };
  }

  protected async reportarFalla(): Promise<void> {
    const r = await this.api.post<SolicitudExterna>('/api/reportes-falla', 'reporteFalla', {
      ...this.falla,
      cama: this.falla.cama || null,
      numeroInventario: this.falla.numeroInventario || null,
      folioEntrega: this.falla.folioEntrega || null
    });
    this.avisar(r);
    this.falla = { cama: '', equipo: '', numeroInventario: '', folioEntrega: '', descripcion: '', prioridad: 'NORMAL' };
  }

  protected async reintentar(): Promise<void> {
    const n = await this.api.post<number>('/api/solicitudes-externas/reintentos', 'reintento', {});
    alert(`Pedidos reenviados: ${n ?? 0}`);
    this.recarga.update((x) => x + 1);
  }

  private avisar(r: SolicitudExterna): void {
    alert(r.estadoEnvio === 'ENVIADA'
      ? `Pedido ${r.folioReferencia} enviado a ${r.modulo}.`
      : `Pedido ${r.folioReferencia} quedó ${r.estadoEnvio}. ${r.ultimoError ?? ''}`);
    this.recarga.update((x) => x + 1);
  }
}

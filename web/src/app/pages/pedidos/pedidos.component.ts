import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Catalogos } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Cama, CatalogoExterno, Hospitalizacion, SolicitudExterna, elementosExternos } from '../../core/modelos';
import { ListaPedidosComponent } from '../../shared/lista-pedidos/lista-pedidos.component';
import { PedidosModulosComponent } from '../paciente/pedidos-modulos/pedidos-modulos.component';

/**
 * Pedidos a todos los módulos relacionados con Piso.
 * Por paciente: Farmacia, Imagenología, Banco de Sangre, Quirófano, Trabajo Social, Consulta Externa y Expediente.
 * Del piso: insumos y equipos a Almacén (CU 33 y 34) y fallas de equipo (CU 42 y 43). Seguimiento y reintento de todos.
 */
@Component({
  selector: 'app-pedidos',
  imports: [FormsModule, EtiquetaPipe, ListaPedidosComponent, PedidosModulosComponent],
  templateUrl: './pedidos.component.html'
})
export class PedidosComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly prioridades = Catalogos.prioridades;
  protected readonly camas = signal<Cama[]>([]);
  protected readonly articulos = signal<Record<string, unknown>[]>([]);
  protected readonly recarga = signal(0);
  protected readonly pacientes = signal<Hospitalizacion[]>([]);
  protected readonly seccion = signal<'paciente' | 'almacen'>('paciente');
  protected folio = '';

  protected buscar = '';
  protected insumos = { cama: '', prioridad: 'NORMAL', partidas: [{ claveArticulo: '', cantidadSolicitada: 1 }] };
  protected falla = { cama: '', equipo: '', numeroInventario: '', folioEntrega: '', descripcion: '', prioridad: 'NORMAL' };

  async ngOnInit(): Promise<void> {
    const [camas, pacientes] = await Promise.all([
      this.api.get<Cama[]>('/api/camas'),
      this.api.get<Hospitalizacion[]>('/api/hospitalizaciones')
    ]);
    this.camas.set(camas);
    this.pacientes.set(pacientes);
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

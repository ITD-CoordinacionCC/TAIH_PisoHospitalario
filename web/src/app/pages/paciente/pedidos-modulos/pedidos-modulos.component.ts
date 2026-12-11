import { ChangeDetectorRef, Component, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { Catalogos, ahoraLocal, conSegundos, hoy } from '../../../core/catalogos';
import { EtiquetaPipe } from '../../../core/etiqueta.pipe';
import { CatalogoExterno, SolicitudExterna, elementosExternos } from '../../../core/modelos';
import { ListaPedidosComponent } from '../../../shared/lista-pedidos/lista-pedidos.component';

type Pedido = 'farmacia' | 'estudio' | 'sangre' | 'recepcion' | 'transfusion' | 'reaccion' | 'cirugia' | 'trabajoSocial' | 'cita' | 'expediente';

/**
 * Pedidos de un paciente a otros módulos: Farmacia (CU 19), Imagenología (CU 35), Banco de Sangre (CU 37, 39 recepción y transfusión, 40),
 * Quirófano (CU 24), Trabajo Social (CU 41), Consulta Externa (CU 47) y Expediente (CU 48).
 */
@Component({
  selector: 'app-pedidos-modulos',
  imports: [FormsModule, EtiquetaPipe, ListaPedidosComponent],
  templateUrl: './pedidos-modulos.component.html'
})
export class PedidosModulosComponent {
  private readonly api = inject(ApiService);
  private readonly cambios = inject(ChangeDetectorRef);
  readonly folio = input.required<string>();
  /** Avisa que se mandó un pedido, para que otras listas se actualicen. */
  readonly enviado = output<void>();
  protected readonly c = Catalogos;
  protected readonly pedido = signal<Pedido>('farmacia');
  protected readonly recarga = signal(0);
  protected readonly estudios = signal<Record<string, unknown>[]>([]);
  protected readonly procedimientos = signal<Record<string, unknown>[]>([]);

  protected readonly opciones: { valor: Pedido; texto: string }[] = [
    { valor: 'farmacia', texto: 'Farmacia' },
    { valor: 'estudio', texto: 'Imagenología' },
    { valor: 'sangre', texto: 'Hemoderivados' },
    { valor: 'recepcion', texto: 'Recepción de sangre' },
    { valor: 'transfusion', texto: 'Transfusión' },
    { valor: 'reaccion', texto: 'Reacción transfusional' },
    { valor: 'cirugia', texto: 'Quirófano' },
    { valor: 'trabajoSocial', texto: 'Trabajo Social' },
    { valor: 'cita', texto: 'Consulta Externa' },
    { valor: 'expediente', texto: 'Expediente' }
  ];

  protected farmacia = { tipoSolicitud: 'RECETA', tipoReceta: 'ORDINARIA', cedulaProfesional: '', prioridad: 'NORMAL',
    partidas: [{ claveMedicamento: '', dosis: '', viaAdministracion: 'ORAL', frecuenciaHoras: 8, duracionDias: 3, cantidadSolicitada: 1 }] };
  protected estudio = { estudio: 'RADIOGRAFIA', indicaciones: '', prioridad: 'NORMAL' };
  protected sangre = { componente: 'ERITROCITOS', cantidad: 1, prioridad: 'NORMAL', folioSolicitudOriginal: '' };
  protected recepcion = { folioSolicitudSangre: '', folioEntrega: '', unidades: '', observacion: '' };
  protected transfusion = { folioSolicitudSangre: '', folioEntrega: '', unidadUid: '', fechaInicio: ahoraLocal().slice(0, 16), fechaFin: '' };
  protected reaccion = { folioEntrega: '', unidadUid: '', gravedad: 'LEVE', descripcion: '' };
  protected cirugia = { claveProcedimiento: '', diagnostico: '', cie10: '', tipoCirugia: 'ELECTIVA', pacienteEmbarazada: false,
    requiereSangre: false, componenteSangre: 'ERITROCITOS', unidadesSangre: 1 };
  protected trabajoSocial = { tipoIntervencion: 'PROBLEMA_ECONOMICO', motivo: '', prioridad: 'NORMAL' };
  protected cita = { especialidad: '', fechaSugerida: hoy(), motivo: '' };
  protected documento = 'HISTORIAL_CLINICO_PISO';

  protected async elegir(p: Pedido): Promise<void> {
    this.pedido.set(p);
    if (p === 'estudio' && this.estudios().length === 0) {
      this.estudios.set(elementosExternos((await this.api.get<CatalogoExterno>('/api/catalogos-externos/estudios')).datos));
    }
    if (p === 'cirugia' && this.procedimientos().length === 0) {
      this.procedimientos.set(elementosExternos((await this.api.get<CatalogoExterno>('/api/catalogos-externos/procedimientos')).datos));
    }
  }

  /** Trae de Banco de Sangre los UID de las unidades de una entrega. */
  protected async traerUnidades(): Promise<void> {
    if (!this.recepcion.folioEntrega.trim()) return;
    const r = await this.api.get<CatalogoExterno>(`/api/catalogos-externos/entregas-sangre/${encodeURIComponent(this.recepcion.folioEntrega.trim())}`);
    const uids = this.buscarUnidades(r.datos);
    if (uids.length) {
      this.recepcion.unidades = uids.join(', ');
      this.cambios.markForCheck();
    }
    else alert('Banco de Sangre no regresó unidades para esa entrega. Captúralas del comprobante.');
  }

  private buscarUnidades(nodo: unknown): string[] {
    if (Array.isArray(nodo)) return nodo.flatMap((x) => (typeof x === 'string' ? [x] : this.buscarUnidades(x)));
    if (nodo && typeof nodo === 'object') {
      const o = nodo as Record<string, unknown>;
      if (typeof o['unidadUid'] === 'string') return [o['unidadUid'] as string];
      return Object.values(o).flatMap((v) => (typeof v === 'object' ? this.buscarUnidades(v) : []));
    }
    return [];
  }

  protected agregarPartida(): void {
    this.farmacia.partidas.push({ claveMedicamento: '', dosis: '', viaAdministracion: 'ORAL', frecuenciaHoras: 8, duracionDias: 3, cantidadSolicitada: 1 });
  }

  protected async enviar(): Promise<void> {
    const base = `/api/hospitalizaciones/${this.folio()}`;
    let r: SolicitudExterna | null = null;
    switch (this.pedido()) {
      case 'farmacia':
        r = await this.api.post(`${base}/solicitudes-medicamento`, 'solicitudMedicamento', this.farmacia);
        break;
      case 'estudio':
        r = await this.api.post(`${base}/solicitudes-estudio`, 'solicitudEstudio', this.estudio);
        break;
      case 'sangre':
        r = await this.api.post(`${base}/solicitudes-sangre`, 'solicitudSangre',
          { ...this.sangre, folioSolicitudOriginal: this.sangre.folioSolicitudOriginal || null });
        break;
      case 'recepcion':
        r = await this.api.post(`${base}/recepciones-sangre`, 'recepcionSangre', {
          folioSolicitudSangre: this.recepcion.folioSolicitudSangre,
          folioEntrega: this.recepcion.folioEntrega,
          unidadesRecibidas: this.recepcion.unidades.split(',').map((u) => u.trim()).filter((u) => u),
          observacion: this.recepcion.observacion || null
        });
        break;
      case 'transfusion':
        await this.api.post(`${base}/transfusiones`, 'transfusion', {
          ...this.transfusion,
          fechaInicio: conSegundos(this.transfusion.fechaInicio),
          fechaFin: this.transfusion.fechaFin ? conSegundos(this.transfusion.fechaFin) : null
        }, 'Transfusión registrada y avisada a Banco de Sangre');
        break;
      case 'reaccion':
        r = await this.api.post(`${base}/reacciones-transfusionales`, 'reaccionTransfusional', this.reaccion);
        break;
      case 'cirugia':
        r = await this.api.post(`${base}/solicitudes-cirugia`, 'solicitudCirugia', {
          ...this.cirugia,
          componenteSangre: this.cirugia.requiereSangre ? this.cirugia.componenteSangre : null,
          unidadesSangre: this.cirugia.requiereSangre ? this.cirugia.unidadesSangre : null
        });
        break;
      case 'trabajoSocial':
        r = await this.api.post(`${base}/solicitudes-trabajo-social`, 'solicitudTrabajoSocial', this.trabajoSocial);
        break;
      case 'cita':
        r = await this.api.post(`${base}/citas-seguimiento`, 'citaSeguimiento', this.cita);
        break;
      case 'expediente':
        r = await this.api.post(`${base}/documentos-expediente`, 'documentoExpediente', { tipoDocumento: this.documento });
        break;
    }
    if (r) this.avisar(r);
    this.recarga.update((n) => n + 1);
    this.enviado.emit();
  }

  private avisar(r: SolicitudExterna): void {
    // El mensaje lo arma la lista: aquí solo se indica si quedó enviado o pendiente.
    const texto = r.estadoEnvio === 'ENVIADA'
      ? `Pedido ${r.folioReferencia} enviado a ${r.modulo}`
      : `Pedido ${r.folioReferencia} quedó ${r.estadoEnvio}: ${r.ultimoError ?? ''}`;
    alert(texto);
  }
}

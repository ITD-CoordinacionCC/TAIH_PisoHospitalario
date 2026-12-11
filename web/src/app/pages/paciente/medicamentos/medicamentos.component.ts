import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { Catalogos, conSegundos } from '../../../core/catalogos';
import { EtiquetaPipe } from '../../../core/etiqueta.pipe';
import { CatalogoExterno, Prescripcion, elementosExternos } from '../../../core/modelos';

/** CU 18: prescribir medicamento con el catálogo de Farmacia. CU 22 y 23: registrar si se aplicó o no. */
@Component({
  selector: 'app-medicamentos',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './medicamentos.component.html'
})
export class MedicamentosComponent {
  private readonly api = inject(ApiService);
  readonly folio = input.required<string>();
  protected readonly vias = Catalogos.vias;
  protected readonly prescripciones = signal<Prescripcion[]>([]);
  protected readonly resultados = signal<Record<string, unknown>[]>([]);
  protected readonly farmaciaSinRespuesta = signal(false);

  protected buscar = '';
  protected forma = this.vacia();

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    this.prescripciones.set(await this.api.get<Prescripcion[]>(`/api/hospitalizaciones/${folio}/prescripciones`));
  }

  protected async buscarMedicamento(): Promise<void> {
    const r = await this.api.get<CatalogoExterno>('/api/catalogos-externos/medicamentos', { buscar: this.buscar });
    this.farmaciaSinRespuesta.set(!r.disponible);
    this.resultados.set(elementosExternos(r.datos));
  }

  protected elegir(m: Record<string, unknown>): void {
    this.forma.claveMedicamento = String(m['claveMedicamento'] ?? '');
    this.forma.nombreMedicamento = `${m['nombreGenerico'] ?? ''} ${m['presentacion'] ?? ''}`.trim();
    this.resultados.set([]);
  }

  protected async prescribir(): Promise<void> {
    await this.api.post(`/api/hospitalizaciones/${this.folio()}/prescripciones`, 'prescripcion', {
      ...this.forma,
      fechaInicio: this.forma.fechaInicio ? conSegundos(this.forma.fechaInicio) : null
    }, 'Medicamento prescrito');
    this.forma = this.vacia();
    await this.cargar(this.folio());
  }

  protected async aplicar(p: Prescripcion, aplicado: boolean): Promise<void> {
    let motivoNoAplicado: string | null = null;
    if (!aplicado) {
      motivoNoAplicado = prompt('¿Por qué no se aplicó?');
      if (!motivoNoAplicado) return;
    }
    await this.api.post(`/api/prescripciones/${p.id}/administraciones`, 'administracion', { aplicado, motivoNoAplicado },
      aplicado ? 'Aplicación registrada' : 'Dosis no administrada registrada');
  }

  private vacia() {
    return { claveMedicamento: '', nombreMedicamento: '', dosis: '', viaAdministracion: 'ORAL', frecuenciaHoras: 8,
      duracionDias: null as number | null, fechaInicio: '' };
  }
}

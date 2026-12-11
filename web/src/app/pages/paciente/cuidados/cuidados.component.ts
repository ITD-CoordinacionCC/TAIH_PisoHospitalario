import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { Catalogos } from '../../../core/catalogos';
import { EtiquetaPipe } from '../../../core/etiqueta.pipe';
import { Dieta, Registro } from '../../../core/modelos';

/** CU 25 a 31: valoración postoperatoria, dieta, tolerancia, cuidados de enfermería y escalas de riesgo. */
@Component({
  selector: 'app-cuidados',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './cuidados.component.html'
})
export class CuidadosComponent {
  private readonly api = inject(ApiService);
  readonly folio = input.required<string>();
  protected readonly c = Catalogos;
  protected readonly dietas = signal<Dieta[]>([]);
  protected readonly registros = signal<Registro[]>([]);

  protected dieta = { tipoDieta: '', indicaciones: '' };
  protected consumo = { comida: 'DESAYUNO', porcentajeConsumido: 100, tolerancia: 'BUENA', observaciones: '' };
  protected cuidado = { tipo: 'ASEO', observaciones: '' };
  protected riesgo = { tipo: 'CAIDAS', puntaje: 0 };
  protected valoracion = { escalaDolor: 0, estadoHerida: '', nivelConciencia: 'ALERTA', hayComplicacion: false, descripcionComplicacion: '' };

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    this.dietas.set(await this.api.get<Dieta[]>(`/api/hospitalizaciones/${folio}/dietas`));
  }

  private ruta(final: string): string {
    return `/api/hospitalizaciones/${this.folio()}/${final}`;
  }

  private anotar(r: Registro): void {
    this.registros.update((l) => [r, ...l]);
  }

  protected async asignarDieta(): Promise<void> {
    await this.api.post(this.ruta('dietas'), 'dieta', this.dieta, 'Dieta asignada');
    this.dieta = { tipoDieta: '', indicaciones: '' };
    await this.cargar(this.folio());
  }

  protected async suspenderDieta(d: Dieta): Promise<void> {
    await this.api.post(`/api/dietas/${d.id}/suspension`, 'suspensionDieta', {}, 'Dieta suspendida');
    await this.cargar(this.folio());
  }

  protected async registrarConsumo(): Promise<void> {
    this.anotar(await this.api.post<Registro>(this.ruta('consumos-alimento'), 'consumoAlimento', this.consumo, 'Tolerancia registrada'));
  }

  protected async registrarCuidado(): Promise<void> {
    this.anotar(await this.api.post<Registro>(this.ruta('cuidados'), 'cuidado', this.cuidado, 'Cuidado registrado'));
    this.cuidado.observaciones = '';
  }

  protected async evaluarRiesgo(): Promise<void> {
    this.anotar(await this.api.post<Registro>(this.ruta('evaluaciones-riesgo'), 'evaluacionRiesgo', this.riesgo, 'Evaluación registrada'));
  }

  protected async valorar(): Promise<void> {
    this.anotar(await this.api.post<Registro>(this.ruta('valoraciones-postoperatorias'), 'valoracionPostoperatoria', this.valoracion,
      'Valoración registrada'));
  }
}

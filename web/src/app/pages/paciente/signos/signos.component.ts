import { Component, effect, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api.service';
import { SignoVital } from '../../../core/modelos';

/** CU 13, 14 y 15: registrar signos vitales, ver su gráfica y las alertas fuera de rango. */
@Component({
  selector: 'app-signos',
  imports: [DatePipe, FormsModule],
  templateUrl: './signos.component.html'
})
export class SignosComponent {
  private readonly api = inject(ApiService);
  readonly folio = input.required<string>();
  protected readonly signos = signal<SignoVital[]>([]);

  protected forma = this.vacia();

  constructor() {
    effect(() => this.cargar(this.folio()));
  }

  private async cargar(folio: string): Promise<void> {
    this.signos.set(await this.api.get<SignoVital[]>(`/api/hospitalizaciones/${folio}/signos-vitales`));
  }

  protected async guardar(): Promise<void> {
    const s = await this.api.post<SignoVital>(`/api/hospitalizaciones/${this.folio()}/signos-vitales`, 'signosVitales', this.forma, 'Signos vitales registrados');
    if (s.fueraDeRango) alert('¡Alerta! Signos fuera de rango:\n' + s.alertas.join('\n'));
    this.forma = this.vacia();
    await this.cargar(this.folio());
  }

  /** Puntos de la gráfica de temperatura (CU 14) en un SVG de 600 × 160. */
  protected puntos(campo: 'temperaturaC' | 'frecuenciaCardiaca' | 'saturacionO2', min: number, max: number): string {
    const lista = [...this.signos()].sort((a, b) => a.fechaToma.localeCompare(b.fechaToma));
    if (lista.length === 0) return '';
    const paso = lista.length > 1 ? 580 / (lista.length - 1) : 0;
    return lista.map((s, i) => `${10 + i * paso},${150 - ((Number(s[campo]) - min) / (max - min)) * 140}`).join(' ');
  }

  private vacia() {
    return { presionSistolica: 120, presionDiastolica: 80, frecuenciaCardiaca: 75, frecuenciaRespiratoria: 16, temperaturaC: 36.6, saturacionO2: 97,
      pesoKg: null as number | null, tallaCm: null as number | null };
  }
}

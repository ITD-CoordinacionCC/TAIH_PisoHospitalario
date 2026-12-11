import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { ahoraLocal } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { DosisProgramada } from '../../core/modelos';

/** CU 21, 22 y 23: horario de medicación del piso y registro de cada dosis. */
@Component({
  selector: 'app-medicacion',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './medicacion.component.html'
})
export class MedicacionComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly dosis = signal<DosisProgramada[]>([]);

  protected desde = ahoraLocal().slice(0, 11) + '00:00';
  protected hasta = ahoraLocal().slice(0, 11) + '23:59';

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    this.dosis.set(await this.api.get<DosisProgramada[]>('/api/horario-medicacion', { desde: `${this.desde}:00`, hasta: `${this.hasta}:00` }));
  }

  protected async registrar(d: DosisProgramada, aplicado: boolean): Promise<void> {
    let motivoNoAplicado: string | null = null;
    if (!aplicado) {
      motivoNoAplicado = prompt('¿Por qué no se aplicó?');
      if (!motivoNoAplicado) return;
    }
    await this.api.post(`/api/prescripciones/${d.prescripcionId}/administraciones`, 'administracion',
      { aplicado, motivoNoAplicado, fecha: d.hora }, aplicado ? 'Dosis aplicada' : 'Dosis no administrada registrada');
    await this.cargar();
  }
}

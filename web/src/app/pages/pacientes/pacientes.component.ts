import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Hospitalizacion } from '../../core/modelos';

/** CU 51: censo de pacientes hospitalizados y búsqueda por paciente. */
@Component({
  selector: 'app-pacientes',
  imports: [DatePipe, FormsModule, RouterLink, EtiquetaPipe],
  templateUrl: './pacientes.component.html'
})
export class PacientesComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly pacientes = signal<Hospitalizacion[]>([]);
  protected pacienteUuid = '';

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    this.pacientes.set(await this.api.get<Hospitalizacion[]>('/api/hospitalizaciones', { pacienteUuid: this.pacienteUuid.trim() }));
  }

  protected limpiar(): void {
    this.pacienteUuid = '';
    this.cargar();
  }
}

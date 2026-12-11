import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Catalogos, hoy } from '../../core/catalogos';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { EntregaTurno } from '../../core/modelos';

/** CU 16 y 17: entrega y recepción de turno. */
@Component({
  selector: 'app-turnos',
  imports: [DatePipe, FormsModule, EtiquetaPipe],
  templateUrl: './turnos.component.html'
})
export class TurnosComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly turnos = Catalogos.turnos;
  protected readonly entregas = signal<EntregaTurno[]>([]);

  protected fecha = hoy();
  protected forma = { turno: 'MATUTINO', fecha: hoy(), observaciones: '' };

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    this.entregas.set(await this.api.get<EntregaTurno[]>('/api/entregas-turno', { fecha: this.fecha }));
  }

  protected async entregar(): Promise<void> {
    await this.api.post('/api/entregas-turno', 'entregaTurno', this.forma, 'Turno entregado');
    this.fecha = this.forma.fecha;
    this.forma.observaciones = '';
    await this.cargar();
  }

  protected async recibir(e: EntregaTurno): Promise<void> {
    const observaciones = prompt('Observaciones al recibir (opcional):') ?? undefined;
    await this.api.post(`/api/entregas-turno/${e.id}/recepcion`, 'recepcionTurno', { observaciones }, 'Turno recibido');
    await this.cargar();
  }
}

import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { EtiquetaPipe } from '../../core/etiqueta.pipe';
import { Ocupacion, Tablero } from '../../core/modelos';

/** CU 50 y 52: tablero de la planta y reporte de ocupación. */
@Component({
  selector: 'app-tablero',
  imports: [DatePipe, DecimalPipe, RouterLink, EtiquetaPipe],
  templateUrl: './tablero.component.html',
  styleUrl: './tablero.component.css'
})
export class TableroComponent implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly tablero = signal<Tablero | null>(null);
  protected readonly ocupacion = signal<Ocupacion | null>(null);

  ngOnInit(): void {
    this.cargar();
  }

  protected async cargar(): Promise<void> {
    const [t, o] = await Promise.all([
      this.api.get<Tablero>('/api/reportes/tablero'),
      this.api.get<Ocupacion>('/api/reportes/ocupacion')
    ]);
    this.tablero.set(t);
    this.ocupacion.set(o);
  }
}

import { Injectable, signal } from '@angular/core';

export interface Notificacion {
  tipo: 'exito' | 'error';
  texto: string;
}

/** Mensajes cortos que aparecen arriba a la derecha y se quitan solos. */
@Injectable({ providedIn: 'root' })
export class NotificacionService {
  readonly actual = signal<Notificacion | null>(null);
  private temporizador?: ReturnType<typeof setTimeout>;

  exito(texto: string): void {
    this.mostrar({ tipo: 'exito', texto });
  }

  error(texto: string): void {
    this.mostrar({ tipo: 'error', texto });
  }

  cerrar(): void {
    this.actual.set(null);
  }

  private mostrar(n: Notificacion): void {
    this.actual.set(n);
    clearTimeout(this.temporizador);
    this.temporizador = setTimeout(() => this.actual.set(null), n.tipo === 'error' ? 7000 : 3500);
  }
}

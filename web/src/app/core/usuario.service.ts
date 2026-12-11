import { Injectable, computed, signal } from '@angular/core';

export interface Usuario {
  nombre: string;
  rol: string;
  personalUuid: string;
}

const LLAVE = 'piso-usuario';

/**
 * CU 1: sesión del personal de piso. Mientras Seguridad no esté conectado,
 * se guarda quién usa la pantalla y se manda su personalUuid en el encabezado X-Personal-Uuid.
 */
@Injectable({ providedIn: 'root' })
export class UsuarioService {
  readonly usuario = signal<Usuario | null>(this.leer());
  readonly conSesion = computed(() => this.usuario() !== null);

  iniciar(usuario: Usuario): void {
    this.usuario.set(usuario);
    try {
      localStorage.setItem(LLAVE, JSON.stringify(usuario));
    } catch {
      /* sin almacenamiento: la sesión dura mientras la pestaña esté abierta */
    }
  }

  cerrar(): void {
    this.usuario.set(null);
    try {
      localStorage.removeItem(LLAVE);
    } catch {
      /* nada que borrar */
    }
  }

  private leer(): Usuario | null {
    try {
      const texto = localStorage.getItem(LLAVE);
      return texto ? (JSON.parse(texto) as Usuario) : null;
    } catch {
      return null;
    }
  }
}

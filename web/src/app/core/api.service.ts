import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { NotificacionService } from './notificacion.service';

/** Respuesta estándar de la API de Piso: { data: { type, attributes } }. */
interface Sobre<T> {
  data: { type: string; attributes: T };
}

/**
 * Llama a la API de Piso Hospitalario. Arma y desarma el formato { data: { type, attributes } }
 * y muestra el error que regresa la API ({ errors: [{ code, title, detail, status }] }).
 */
@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly notificacion = inject(NotificacionService);

  async get<T>(ruta: string, parametros?: Record<string, string | null | undefined>): Promise<T> {
    let params = new HttpParams();
    for (const [clave, valor] of Object.entries(parametros ?? {})) {
      if (valor !== null && valor !== undefined && valor !== '') params = params.set(clave, valor);
    }
    try {
      const r = await firstValueFrom(this.http.get<Sobre<T>>(ruta, { params }));
      return r.data.attributes;
    } catch (e) {
      throw this.manejarError(e);
    }
  }

  async post<T>(ruta: string, tipo: string, atributos: object = {}, mensajeExito?: string): Promise<T> {
    return this.enviar<T>('POST', ruta, tipo, atributos, mensajeExito);
  }

  async put<T>(ruta: string, tipo: string, atributos: object, mensajeExito?: string): Promise<T> {
    return this.enviar<T>('PUT', ruta, tipo, atributos, mensajeExito);
  }

  async delete(ruta: string, mensajeExito?: string): Promise<void> {
    try {
      await firstValueFrom(this.http.delete(ruta));
      if (mensajeExito) this.notificacion.exito(mensajeExito);
    } catch (e) {
      throw this.manejarError(e);
    }
  }

  private async enviar<T>(metodo: 'POST' | 'PUT', ruta: string, tipo: string, atributos: object, mensajeExito?: string): Promise<T> {
    const cuerpo = { data: { type: tipo, attributes: atributos } };
    try {
      const r = await firstValueFrom(this.http.request<Sobre<T> | null>(metodo, ruta, { body: cuerpo }));
      if (mensajeExito) this.notificacion.exito(mensajeExito);
      return (r?.data?.attributes ?? null) as T;
    } catch (e) {
      throw this.manejarError(e);
    }
  }

  private manejarError(e: unknown): Error {
    let mensaje = 'Ocurrió un error inesperado.';
    if (e instanceof HttpErrorResponse) {
      const error = e.error?.errors?.[0];
      if (error) mensaje = error.detail || error.title;
      else if (e.status === 0) mensaje = 'No hay conexión con la API de Piso (puerto 5106). ¿Está prendida?';
      else mensaje = `La API respondió ${e.status}.`;
    }
    this.notificacion.error(mensaje);
    return new Error(mensaje);
  }
}

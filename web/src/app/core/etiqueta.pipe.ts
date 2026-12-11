import { Pipe, PipeTransform } from '@angular/core';
import { etiqueta } from './catalogos';

/** Muestra un valor de catálogo legible: {{ 'EN_LIMPIEZA' | etiqueta }} → "En limpieza". */
@Pipe({ name: 'etiqueta' })
export class EtiquetaPipe implements PipeTransform {
  transform(valor: string | null | undefined): string {
    return etiqueta(valor);
  }
}

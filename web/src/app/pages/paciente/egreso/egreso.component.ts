import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../../core/api.service';
import { Catalogos, ahoraLocal, conSegundos, hoy } from '../../../core/catalogos';
import { EtiquetaPipe } from '../../../core/etiqueta.pipe';
import { Cama, SolicitudExterna } from '../../../core/modelos';

interface Personal {
  personalUuid: string;
  nombre: string;
  rol: string;
}

/**
 * Estancia: traslado de cama (CU 6) y enfermera asignada (CU 9).
 * Egreso: alta (CU 45), resumen (CU 46), cita de seguimiento (CU 47), documentos al Expediente (CU 48) y defunción (CU 49).
 */
@Component({
  selector: 'app-egreso',
  imports: [FormsModule, EtiquetaPipe],
  templateUrl: './egreso.component.html'
})
export class EgresoComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  readonly folio = input.required<string>();

  protected readonly c = Catalogos;
  protected readonly libres = signal<Cama[]>([]);
  protected readonly enfermeras = signal<Personal[]>([]);

  protected traslado = { camaDestino: '', motivo: '' };
  protected enfermera = { enfermeraUuid: '', turno: 'MATUTINO', fecha: hoy() };
  protected resumen = { resumen: '', indicacionesCasa: '' };
  protected cita = { especialidad: '', fechaSugerida: hoy(), motivo: '' };
  protected documento = 'HISTORIAL_CLINICO_PISO';
  protected alta = { tipoAlta: 'MEJORIA', motivo: '' };
  protected defuncion = { fechaDefuncion: ahoraLocal().slice(0, 16), causa: '' };

  async ngOnInit(): Promise<void> {
    const [libres, personal] = await Promise.all([
      this.api.get<Cama[]>('/api/camas', { estado: 'LIBRE' }),
      this.api.get<{ disponible: boolean; elementos: Personal[] }>('/api/catalogos-externos/enfermeras')
    ]);
    this.libres.set(libres);
    this.enfermeras.set(personal.elementos ?? []);
  }

  private ruta(final: string): string {
    return `/api/hospitalizaciones/${this.folio()}/${final}`;
  }

  private informar(r: SolicitudExterna, accion: string): void {
    alert(r.estadoEnvio === 'ENVIADA'
      ? `${accion}: enviado a ${r.modulo} (${r.folioReferencia}).`
      : `${accion}: quedó ${r.estadoEnvio}. ${r.ultimoError ?? ''}`);
  }

  protected async trasladar(): Promise<void> {
    await this.api.post(this.ruta('traslados'), 'traslado', this.traslado, `Paciente trasladado a ${this.traslado.camaDestino}`);
    location.reload();
  }

  protected async asignarEnfermera(): Promise<void> {
    await this.api.post(this.ruta('asignaciones-enfermeria'), 'asignacionEnfermeria', this.enfermera, 'Enfermera asignada');
  }

  protected async guardarResumen(): Promise<void> {
    await this.api.post(this.ruta('resumen-alta'), 'resumenAlta', this.resumen, 'Resumen de alta guardado');
  }

  protected async pedirCita(): Promise<void> {
    this.informar(await this.api.post<SolicitudExterna>(this.ruta('citas-seguimiento'), 'citaSeguimiento', this.cita), 'Cita de seguimiento');
  }

  protected async enviarDocumento(): Promise<void> {
    this.informar(await this.api.post<SolicitudExterna>(this.ruta('documentos-expediente'), 'documentoExpediente',
      { tipoDocumento: this.documento }), 'Documento al Expediente');
  }

  protected async darAlta(): Promise<void> {
    if (!confirm('¿Registrar el alta? La cama quedará en limpieza.')) return;
    await this.api.post(this.ruta('alta'), 'alta', this.alta, 'Alta registrada y avisada a Trabajo Social');
    this.router.navigate(['/pacientes']);
  }

  protected async registrarDefuncion(): Promise<void> {
    if (!confirm('¿Registrar la defunción? Se notificará a Trabajo Social.')) return;
    await this.api.post(this.ruta('defuncion'), 'defuncion',
      { fechaDefuncion: conSegundos(this.defuncion.fechaDefuncion), causa: this.defuncion.causa }, 'Defunción notificada a Trabajo Social');
    this.router.navigate(['/pacientes']);
  }
}

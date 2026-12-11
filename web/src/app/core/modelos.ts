/** Datos que regresa la API de Piso Hospitalario (dentro de data.attributes). */

export interface Cama {
  habitacion: string;
  cama: string;
  estado: string;
}

export interface Habitacion {
  habitacion: string;
  camas: Cama[];
}

export interface ReservaCama {
  folioReserva: string;
  moduloOrigen: string;
  folioReferencia: string;
  pacienteUuid: string;
  servicio: string;
  estado: string;
  prioridad: string;
  habitacion: string | null;
  cama: string | null;
  fechaSolicitud: string;
  fechaAsignacion: string | null;
  fechaIngreso: string | null;
  motivoRechazo: string | null;
}

export interface Hospitalizacion {
  folioHospitalizacion: string;
  folioReserva: string | null;
  pacienteUuid: string;
  servicio: string;
  habitacion: string;
  cama: string;
  fechaIngreso: string;
  estado: string;
}

export interface Diagnostico {
  codigoCie10: string;
  descripcion: string;
  tipo: string;
  certeza: string;
}

export interface NotaHistorial {
  id: string;
  fecha: string;
  medicoUuid: string | null;
  evolucion: string;
  diagnosticos: Diagnostico[];
}

export interface Indicacion {
  id: string;
  descripcion: string;
  estado: string;
  fechaInicio: string;
  fechaModificacion: string | null;
  justificacion: string | null;
}

export interface SignoVital {
  id: string;
  fechaToma: string;
  presionSistolica: number;
  presionDiastolica: number;
  frecuenciaCardiaca: number;
  frecuenciaRespiratoria: number;
  temperaturaC: number;
  saturacionO2: number;
  pesoKg: number | null;
  tallaCm: number | null;
  fueraDeRango: boolean;
  alertas: string[];
}

export interface Prescripcion {
  id: string;
  claveMedicamento: string;
  nombreMedicamento: string;
  dosis: string;
  viaAdministracion: string;
  frecuenciaHoras: number;
  duracionDias: number | null;
  fechaInicio: string;
  estado: string;
}

export interface DosisProgramada {
  prescripcionId: string;
  habitacion: string;
  cama: string;
  nombreMedicamento: string;
  dosis: string;
  viaAdministracion: string;
  hora: string;
  registrada: boolean;
}

export interface Dieta {
  id: string;
  tipoDieta: string;
  indicaciones: string | null;
  estado: string;
  fechaInicio: string;
}

export interface Registro {
  id: string;
  fecha: string;
  tipo: string;
  detalle: string;
}

export interface Procedimiento {
  id: string;
  descripcion: string;
  fechaIndicado: string;
  fechaRealizado: string | null;
  observaciones: string | null;
}

export interface SolicitudExterna {
  folioReferencia: string;
  modulo: string;
  tipo: string;
  estadoEnvio: string;
  folioExterno: string | null;
  estadoExterno: string | null;
  fechaCreacion: string;
  fechaActualizacion: string | null;
  ultimoError: string | null;
  ultimaRespuesta: unknown;
}

export interface CatalogoExterno {
  disponible: boolean;
  datos: unknown;
}

export interface EventoAgenda {
  id: string;
  folioHospitalizacion: string;
  tipo: string;
  fechaProgramada: string;
  duracionMinutos: number;
  descripcion: string;
  medicoUuid: string | null;
  estado: string;
  habitacion: string;
  cama: string;
  fechaRealizado: string | null;
  observaciones: string | null;
  motivoCambio: string | null;
}

export interface HorarioMedico {
  id: string;
  medicoUuid: string;
  fecha: string;
  horaInicio: string;
  horaFin: string;
}

export interface AgendaMedico {
  medicoUuid: string;
  fecha: string;
  horarios: HorarioMedico[];
  eventos: EventoAgenda[];
}

export interface EntregaTurno {
  id: string;
  turno: string;
  fecha: string;
  entregaUuid: string | null;
  observaciones: string;
  fechaEntrega: string;
  recibeUuid: string | null;
  fechaRecepcion: string | null;
  observacionesRecepcion: string | null;
}

export interface Conteo {
  clave: string;
  total: number;
}

export interface Alerta {
  habitacion: string;
  cama: string;
  fechaToma: string;
  alertas: string;
}

export interface Tablero {
  camasPorEstado: Conteo[];
  pacientesHospitalizados: number;
  solicitudesCamaPendientes: number;
  pedidosSinEnviar: number;
  alertasUltimas24Horas: Alerta[];
}

export interface Ocupacion {
  totalCamas: number;
  ocupadas: number;
  libres: number;
  porcentajeOcupacion: number;
  porHabitacion: { habitacion: string; camas: number; ocupadas: number }[];
}

/** Elemento { type, id?, attributes } que regresan los catálogos de otros módulos. */
export interface ElementoExterno {
  type?: string;
  id?: string;
  attributes?: Record<string, unknown>;
}

/** Saca la lista de elementos de la respuesta de otro módulo, venga como { data: [...] } o { data: { attributes: [...] } }. */
export function elementosExternos(datos: unknown): Record<string, unknown>[] {
  const raiz = (datos as { data?: unknown } | null)?.data;
  if (Array.isArray(raiz)) return raiz.map((e: ElementoExterno) => e.attributes ?? (e as Record<string, unknown>));
  const atributos = (raiz as { attributes?: unknown } | undefined)?.attributes;
  if (Array.isArray(atributos)) return atributos as Record<string, unknown>[];
  return [];
}

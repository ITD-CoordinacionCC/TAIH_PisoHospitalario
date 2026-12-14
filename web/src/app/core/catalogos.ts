/** Catálogos que valida la API de Piso. */
export const Catalogos = {
  estadosCama: ['LIBRE', 'OCUPADA', 'EN_LIMPIEZA', 'EN_MANTENIMIENTO'],
  servicios: ['HOSPITALIZACION', 'TERAPIA_INTENSIVA', 'RECUPERACION_QUIRURGICA'],
  modulosOrigen: ['URG', 'CE', 'QX'],
  prioridades: ['NORMAL', 'URGENTE'],
  turnos: ['MATUTINO', 'VESPERTINO', 'NOCTURNO'],
  tiposCuidado: ['ASEO', 'CAMBIO_POSICION', 'MOVILIDAD'],
  tiposRiesgo: ['CAIDAS', 'ULCERAS'],
  comidas: ['DESAYUNO', 'COMIDA', 'CENA', 'COLACION'],
  tolerancias: ['BUENA', 'REGULAR', 'MALA'],
  vias: ['ORAL', 'INTRAVENOSA', 'INTRAMUSCULAR', 'SUBCUTANEA', 'TOPICA', 'INHALADA', 'SUBLINGUAL', 'RECTAL'],
  tiposSolicitudFarmacia: ['RECETA', 'DOSIS_UNITARIA', 'MATERIAL_CURACION'],
  estudios: ['RADIOGRAFIA', 'RADIOGRAFIA_PORTATIL', 'FLUOROSCOPIA', 'ULTRASONIDO', 'TOMOGRAFIA', 'RESONANCIA'],
  componentesSangre: ['ERITROCITOS', 'PLASMA_FRESCO_CONGELADO', 'PLAQUETAS', 'CRIOPRECIPITADO'],
  gravedades: ['LEVE', 'MODERADA', 'GRAVE'],
  tiposCirugia: ['ELECTIVA', 'URGENTE', 'EMERGENCIA'],
  tiposIntervencion: [
    'SIN_RESPONSABLE', 'PROBLEMA_ECONOMICO', 'TRASLADO', 'EQUIPO_MEDICO_CASA', 'PACIENTE_NO_IDENTIFICADO',
    'SOSPECHA_ABANDONO_VIOLENCIA', 'SEGUIMIENTO_ALTA', 'OTRO'
  ],
  especialidadesConsultaExterna: [
    'Medicina General', 'Pediatría', 'Ginecología y Obstetricia', 'Medicina Interna', 'Cardiología', 'Traumatología y Ortopedia'
  ],
  tiposAlta: ['MEJORIA', 'TRASLADO', 'VOLUNTARIA'],
  tiposDocumento: ['HISTORIAL_CLINICO_PISO', 'RESUMEN_ESTANCIA'],
  tiposEvento: ['PASE_VISITA', 'PROCEDIMIENTO', 'ESTUDIO', 'INTERCONSULTA'],
  roles: [
    { valor: 'HOS_MEDICO', nombre: 'Médico' },
    { valor: 'HOS_ENFERMERO', nombre: 'Enfermería' },
    { valor: 'HOS_JEFE_PISO', nombre: 'Jefe de piso' },
    { valor: 'HOS_ADMIN', nombre: 'Administrador' }
  ]
};

/** "EN_LIMPIEZA" → "En limpieza". */
export function etiqueta(valor: string | null | undefined): string {
  if (!valor) return '';
  const texto = valor.replace(/_/g, ' ').toLowerCase();
  return texto.charAt(0).toUpperCase() + texto.slice(1);
}

/** Fecha y hora local para la API: 2026-12-10T09:30:00. */
export function ahoraLocal(): string {
  const d = new Date();
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 19);
}

/** Fecha de hoy: 2026-12-10. */
export function hoy(): string {
  return ahoraLocal().slice(0, 10);
}

/** El valor de un input datetime-local ("2026-12-10T09:30") con segundos. */
export function conSegundos(valor: string): string {
  return valor.length === 16 ? `${valor}:00` : valor;
}

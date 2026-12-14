namespace PisoHospitalario.Domain.Constantes;

/// <summary>Códigos de los módulos del hospital.</summary>
public static class Modulos
{
    public const string PisoHospitalario = "HOS";
    public const string Urgencias = "URG";
    public const string ConsultaExterna = "CE";
    public const string Quirofano = "QX";
    public const string Expediente = "EXP";
    public const string Farmacia = "FAR";
    public const string Almacen = "ALM";
    public const string Imagenologia = "IMG";
    public const string BancoSangre = "BS";
    public const string TrabajoSocial = "TS";
    public const string Seguridad = "SEG";

    public static readonly string[] Todos =
        { Almacen, BancoSangre, ConsultaExterna, Expediente, Imagenologia, PisoHospitalario, Quirofano, Seguridad, Farmacia, TrabajoSocial, Urgencias };
}

/// <summary>Especialidades de Consulta Externa (dueño CE), con sus nombres exactos.</summary>
public static class EspecialidadesConsultaExterna
{
    public static readonly string[] Todas =
    {
        "Medicina General", "Pediatría", "Ginecología y Obstetricia", "Medicina Interna", "Cardiología", "Traumatología y Ortopedia"
    };
}

/// <summary>Catálogo estadoCama (dueño PH).</summary>
public static class EstadosCama
{
    public const string Libre = "LIBRE";
    public const string Ocupada = "OCUPADA";
    public const string EnLimpieza = "EN_LIMPIEZA";
    public const string EnMantenimiento = "EN_MANTENIMIENTO";
    public static readonly string[] Todos = { Libre, Ocupada, EnLimpieza, EnMantenimiento };
}

/// <summary>Catálogo servicioCama (dueño PH).</summary>
public static class ServiciosCama
{
    public const string Hospitalizacion = "HOSPITALIZACION";
    public const string RecuperacionQuirurgica = "RECUPERACION_QUIRURGICA";
    public const string TerapiaIntensiva = "TERAPIA_INTENSIVA";
    public static readonly string[] Todos = { Hospitalizacion, RecuperacionQuirurgica, TerapiaIntensiva };
}

public static class EstadosReserva
{
    public const string Solicitada = "SOLICITADA";
    public const string Asignada = "ASIGNADA";
    public const string PacienteIngresado = "PACIENTE_INGRESADO";
    public const string Rechazada = "RECHAZADA";
}

public static class EstadosHospitalizacion
{
    public const string Hospitalizado = "HOSPITALIZADO";
    public const string Egresado = "EGRESADO";
}

public static class TiposAlta
{
    public const string Mejoria = "MEJORIA";
    public const string Traslado = "TRASLADO";
    public const string Voluntaria = "VOLUNTARIA";
    public const string Defuncion = "DEFUNCION";
    public static readonly string[] Todos = { Mejoria, Traslado, Voluntaria, Defuncion };
}

public static class Prioridades
{
    public const string Normal = "NORMAL";
    public const string Urgente = "URGENTE";
    public static readonly string[] Todos = { Normal, Urgente };
}

public static class EstadosIndicacion
{
    public const string Activa = "ACTIVA";
    public const string Modificada = "MODIFICADA";
    public const string Suspendida = "SUSPENDIDA";
}

public static class Turnos
{
    public const string Matutino = "MATUTINO";
    public const string Vespertino = "VESPERTINO";
    public const string Nocturno = "NOCTURNO";
    public static readonly string[] Todos = { Matutino, Vespertino, Nocturno };
}

public static class TiposCuidado
{
    public const string Aseo = "ASEO";
    public const string CambioPosicion = "CAMBIO_POSICION";
    public const string Movilidad = "MOVILIDAD";
    public static readonly string[] Todos = { Aseo, CambioPosicion, Movilidad };
}

public static class TiposRiesgo
{
    public const string Caidas = "CAIDAS";
    public const string Ulceras = "ULCERAS";
    public static readonly string[] Todos = { Caidas, Ulceras };
}

/// <summary>Estado del envío de un pedido a otro módulo.</summary>
public static class EstadosEnvio
{
    public const string Pendiente = "PENDIENTE";
    public const string Enviada = "ENVIADA";
    public const string Rechazada = "RECHAZADA";
}

/// <summary>Tipos de pedido que Piso manda a otros módulos.</summary>
public static class TiposSolicitudExterna
{
    public const string Medicamento = "MEDICAMENTO";
    public const string Cirugia = "CIRUGIA";
    public const string Insumos = "INSUMOS";
    public const string Falla = "FALLA";
    public const string Estudio = "ESTUDIO";
    public const string Sangre = "SANGRE";
    public const string Transfusion = "TRANSFUSION";
    public const string RecepcionSangre = "RECEPCION_SANGRE";
    public const string ReaccionTransfusional = "REACCION_TRANSFUSIONAL";
    public const string TrabajoSocial = "TRABAJO_SOCIAL";
    public const string Cita = "CITA";
    public const string Documento = "DOCUMENTO";
}

/// <summary>Roles que Piso necesita en Seguridad.</summary>
public static class Roles
{
    // Roles de Piso en el catálogo de Seguridad (HOS_*) y SERVICIO para los tokens de otros módulos.
    public const string Medico = "HOS_MEDICO";
    public const string Enfermeria = "HOS_ENFERMERO";
    public const string JefePiso = "HOS_JEFE_PISO";
    public const string Admin = "HOS_ADMIN";
    public const string Servicio = "SERVICIO";

    /// <summary>Gestión del piso (camas, reservas, turnos): jefe de piso y administrador.</summary>
    public const string Personal = JefePiso + "," + Admin;

    public const string ExternosYPersonal = Servicio + "," + Personal;
    public const string Clinicos = Medico + "," + Enfermeria;
    public const string Todos = Medico + "," + Enfermeria + "," + Personal;
}

/// <summary>Prefijos de folio de Piso.</summary>
public static class PrefijosFolio
{
    public const string ReservaCama = "HOS-RC";
    public const string Hospitalizacion = "HOS-HP";
    public const string IngresoPostoperatorio = "HOS-ING";
    public const string Medicamento = "HOS-SM";
    public const string Requisicion = "HOS-RQ";
    public const string Mantenimiento = "HOS-MT";
    public const string Estudio = "HOS-SE";
    public const string Sangre = "HOS-SS";
    public const string Transfusion = "HOS-TR";
    public const string RecepcionSangre = "HOS-RS";
    public const string Reaccion = "HOS-RT";
    public const string TrabajoSocial = "HOS-TS";
    public const string Cirugia = "HOS-QX";
    public const string Cita = "HOS-CT";
    public const string Documento = "HOS-DC";
}

/// <summary>Catálogo de componentes sanguíneos (dueño BS, convención v0.3.0).</summary>
public static class ComponentesSangre
{
    public const string Eritrocitos = "ERITROCITOS";
    public const string PlasmaFrescoCongelado = "PLASMA_FRESCO_CONGELADO";
    public const string Plaquetas = "PLAQUETAS";
    public const string Crioprecipitado = "CRIOPRECIPITADO";
    public static readonly string[] Todos = { Eritrocitos, PlasmaFrescoCongelado, Plaquetas, Crioprecipitado };
}

/// <summary>Tipos de evento de la agenda médica (CU 44 y 54).</summary>
public static class TiposEventoAgenda
{
    public const string PaseVisita = "PASE_VISITA";
    public const string Procedimiento = "PROCEDIMIENTO";
    public const string Estudio = "ESTUDIO";
    public const string Interconsulta = "INTERCONSULTA";
    public static readonly string[] Todos = { PaseVisita, Procedimiento, Estudio, Interconsulta };
}

/// <summary>Estados de un evento de la agenda médica (CU 55 a 57).</summary>
public static class EstadosEventoAgenda
{
    public const string Programado = "PROGRAMADO";
    public const string Realizado = "REALIZADO";
    public const string Cancelado = "CANCELADO";
}

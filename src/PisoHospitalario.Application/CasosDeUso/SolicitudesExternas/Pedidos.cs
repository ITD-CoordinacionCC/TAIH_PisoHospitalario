using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

public sealed record PartidaMedicamento(
    string ClaveMedicamento, string? Dosis, string? ViaAdministracion, int? FrecuenciaHoras, int? DuracionDias, int CantidadSolicitada);

/// <summary>
/// CU 19: solicitar medicamento o material de curación a Farmacia.
/// Receta y material de curación van a POST /api/recetas; la dosis unitaria va a POST /api/despachos-hospitalarios.
/// </summary>
public sealed record SolicitarMedicamentoCommand(
    string FolioHospitalizacion, string TipoSolicitud, string? CedulaProfesional, string? Prioridad,
    IReadOnlyList<PartidaMedicamento> Partidas, string? TipoReceta = null) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarMedicamentoHandler(IPisoEscritura db, IUsuarioActual usuario, IReloj reloj, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarMedicamentoCommand, SolicitudExternaDto>
{
    private static readonly string[] Tipos = { "RECETA", "DOSIS_UNITARIA", "MATERIAL_CURACION" };
    private static readonly string[] TiposReceta = { "ORDINARIA", "RESURTIBLE" };

    public async Task<SolicitudExternaDto> Handle(SolicitarMedicamentoCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.TipoSolicitud, Tipos, "tipoSolicitud");
        Busquedas.Validar(request.Partidas is { Count: > 0 }, "PARTIDAS_REQUERIDAS", "Agrega al menos un medicamento o material.");
        Busquedas.Validar(request.Partidas.All(p => p.CantidadSolicitada > 0), "CANTIDAD_NO_VALIDA", "Las cantidades deben ser mayores a cero.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var esMaterial = request.TipoSolicitud == "MATERIAL_CURACION";
        var esDosisUnitaria = request.TipoSolicitud == "DOSIS_UNITARIA";
        var tipoReceta = esDosisUnitaria || esMaterial ? null : request.TipoReceta ?? "ORDINARIA";
        if (tipoReceta is not null) Busquedas.ValidarCatalogo(tipoReceta, TiposReceta, "tipoReceta");
        var fechaEmision = reloj.Ahora;
        var (ruta, rutaConsulta, tipo) = esDosisUnitaria
            ? ("/api/despachos-hospitalarios", "/api/despachos-hospitalarios/{folio}", "despachoHospitalario")
            : ("/api/recetas", "/api/recetas/{folio}", "receta");

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Medicamento, Modulos.Farmacia, TiposSolicitudExterna.Medicamento, ruta, rutaConsulta,
            (folio, _) => Sobres.Crear(tipo, new
            {
                moduloOrigen = Modulos.PisoHospitalario,
                folioReferencia = folio,
                tipoSolicitud = request.TipoSolicitud,
                tipoReceta,
                // Dosis unitaria: Farmacia pide el tipo de despacho y dónde se entrega (texto libre, la cama de Piso).
                tipoDespacho = esDosisUnitaria ? "UNIDOSIS_SDU" : null,
                camaOSala = esDosisUnitaria ? h.Cama?.Numero : null,
                fechaEmision,
                pacienteUuid = h.PacienteUuid,
                habitacion = h.Cama?.Habitacion?.Numero,
                cama = h.Cama?.Numero,
                solicitanteUuid = usuario.PersonalUuid,
                medicoPersonalUuid = esMaterial ? null : usuario.PersonalUuid,
                cedulaMedico = esMaterial ? null : request.CedulaProfesional,
                prioridad,
                partidas = request.Partidas.Select(p => new
                {
                    claveMedicamento = p.ClaveMedicamento,
                    dosis = esMaterial ? null : p.Dosis,
                    viaAdministracion = esMaterial ? null : p.ViaAdministracion,
                    frecuenciaHoras = esMaterial ? null : p.FrecuenciaHoras,
                    duracionDias = esMaterial ? null : p.DuracionDias,
                    cantidadSolicitada = p.CantidadSolicitada
                })
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>CU 24: solicitar cirugía a Quirófano (su POST /api/externa/v1/solicitudes-cirugia; claveOrigen evita duplicados al reintentar).</summary>
public sealed record SolicitarCirugiaCommand(
    string FolioHospitalizacion, string ClaveProcedimiento, string Diagnostico, string? Cie10, string TipoCirugia,
    bool PacienteEmbarazada, bool RequiereSangre, string? ComponenteSangre, int? UnidadesSangre) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarCirugiaHandler(IPisoEscritura db, IUsuarioActual usuario, IClienteModulos cliente,
    IReloj reloj, IServicioSolicitudesExternas solicitudes) : IRequestHandler<SolicitarCirugiaCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(SolicitarCirugiaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.TipoCirugia, new[] { "ELECTIVA", "URGENTE", "EMERGENCIA" }, "tipoCirugia");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.ClaveProcedimiento), "PROCEDIMIENTO_REQUERIDO", "claveProcedimiento es obligatorio.");
        if (request.RequiereSangre)
        {
            Busquedas.ValidarCatalogo(request.ComponenteSangre, ComponentesSangre.Todos, "componenteSangre");
            Busquedas.Validar(request.UnidadesSangre is > 0, "UNIDADES_REQUERIDAS", "La cirugía requiere sangre, pero no indica cuántas unidades.");
        }
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var edad = await EdadPacienteAsync(h.PacienteUuid, ct);

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Cirugia, Modulos.Quirofano, TiposSolicitudExterna.Cirugia,
            "/api/externa/v1/solicitudes-cirugia", "/api/externa/v1/solicitudes-cirugia/{folio}",
            (folio, claveOrigen) => Sobres.Crear("solicitudCirugia", new
            {
                moduloOrigen = Modulos.PisoHospitalario,
                folioReferencia = folio,
                claveOrigen,
                pacienteUuid = h.PacienteUuid,
                medicoSolicitanteUuid = usuario.PersonalUuid,
                claveProcedimiento = request.ClaveProcedimiento,
                diagnostico = request.Diagnostico,
                cie10 = request.Cie10,
                tipoCirugia = request.TipoCirugia,
                edadPaciente = edad,
                pacienteEmbarazada = request.PacienteEmbarazada,
                requiereSangre = request.RequiereSangre,
                componenteSangre = request.RequiereSangre ? request.ComponenteSangre : null,
                unidadesSangre = request.RequiereSangre ? request.UnidadesSangre : null
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }

    /// <summary>La edad sale de la fecha de nacimiento que da Expediente (EXP-1). Si no responde, va en null.</summary>
    private async Task<int?> EdadPacienteAsync(Guid pacienteUuid, CancellationToken ct)
    {
        var paciente = await cliente.ConsultarAsync(Modulos.Expediente, $"/api/pacientes/{pacienteUuid}", ct);
        if (!paciente.Exito || !DateOnly.TryParse(paciente.LeerTexto("fechaNacimiento"), out var nacimiento)) return null;
        var hoy = DateOnly.FromDateTime(reloj.Ahora);
        var edad = hoy.Year - nacimiento.Year;
        if (nacimiento > hoy.AddYears(-edad)) edad--;
        return edad;
    }
}

public sealed record PartidaInsumo(string ClaveArticulo, int CantidadSolicitada);

/// <summary>CU 33: solicitar insumos y equipos a Almacén (ropa, pañales, cómodos, respiradores…).</summary>
public sealed record SolicitarInsumosCommand(string? Cama, string? Prioridad, IReadOnlyList<PartidaInsumo> Partidas) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarInsumosHandler(IPisoEscritura db, IConfiguracionPiso configuracion, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarInsumosCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(SolicitarInsumosCommand request, CancellationToken ct)
    {
        Busquedas.Validar(request.Partidas is { Count: > 0 }, "PARTIDAS_REQUERIDAS", "Agrega al menos un artículo.");
        Busquedas.Validar(request.Partidas.All(p => p.CantidadSolicitada > 0), "CANTIDAD_NO_VALIDA", "Las cantidades deben ser mayores a cero.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");
        Cama? cama = request.Cama is null ? null : await db.CamaPorNumeroAsync(request.Cama, ct);

        // Formato de Almacén (JSON plano, sin data/attributes): borradorId (se conserva al reintentar), área de Piso,
        // prioridad y partidas. El folio, la habitación y la cama se quedan en Piso, ligados al folio que regresa Almacén.
        // El solicitante va en el token.
        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Requisicion, Modulos.Almacen, TiposSolicitudExterna.Insumos,
            "/api/solicitudes-insumos", "/api/solicitudes-insumos/{folio}/seguimiento",
            (_, borradorId) => new
            {
                borradorId,
                areaSolicitanteId = configuracion.AreaSolicitanteAlmacen,
                moduloOrigen = Modulos.PisoHospitalario,
                prioridad,
                partidas = request.Partidas.Select(p => new { clave = p.ClaveArticulo, cantidad = p.CantidadSolicitada })
            },
            CamaId: cama?.Id), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>CU 42: reportar a Almacén una falla de habitación o de equipo (su CU-50). La cama queda en mantenimiento.</summary>
public sealed record ReportarFallaCommand(
    string? Cama, string Equipo, string? NumeroInventario, string? FolioEntrega, string Descripcion, string? Prioridad) : IRequest<SolicitudExternaDto>;

public sealed class ReportarFallaHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<ReportarFallaCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(ReportarFallaCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Equipo), "EQUIPO_REQUERIDO", "Indica el equipo o la parte de la habitación.");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Descripcion), "DESCRIPCION_REQUERIDA", "Describe la falla.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");

        // Almacén pide habitación y cama en todos los reportes.
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Cama), "CAMA_REQUERIDA", "Indica la cama donde está el equipo con falla.");
        var cama = await db.CamaPorNumeroAsync(request.Cama!, ct);
        if (cama is { Estado: EstadosCama.Libre or EstadosCama.EnLimpieza }) cama.Estado = EstadosCama.EnMantenimiento;

        // Formato del CU-50 de Almacén (JSON plano). Responde folio y estado ABIERTO; al cerrar, equipoDisponible.
        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Mantenimiento, Modulos.Almacen, TiposSolicitudExterna.Falla,
            "/api/reportes-mantenimiento", "/api/reportes-mantenimiento/{folio}",
            (folio, _) => new
            {
                folioReferencia = folio,
                habitacion = cama.Habitacion?.Numero,
                cama = cama.Numero,
                equipo = request.Equipo,
                numeroInventario = request.NumeroInventario,
                folioEntrega = request.FolioEntrega,
                descripcion = request.Descripcion,
                prioridad,
                reportadoPorUuid = usuario.PersonalUuid
            },
            CamaId: cama.Id), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>CU 35: solicitar un estudio a Imagenología (POST /api/solicitudes). El resultado (CU 36) llega en el GET: realizacion e informe (hallazgos, impresion).</summary>
public sealed record SolicitarEstudioCommand(string FolioHospitalizacion, string Estudio, string Indicaciones, string? Prioridad) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarEstudioHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarEstudioCommand, SolicitudExternaDto>
{
    /// <summary>Catálogo de Imagenología (10 de diciembre).</summary>
    public static readonly string[] Estudios = { "RADIOGRAFIA", "RADIOGRAFIA_PORTATIL", "FLUOROSCOPIA", "ULTRASONIDO", "TOMOGRAFIA", "RESONANCIA" };


    public async Task<SolicitudExternaDto> Handle(SolicitarEstudioCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Estudio, Estudios, "estudio");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Indicaciones), "INDICACIONES_REQUERIDAS", "Escribe la indicación clínica.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Estudio, Modulos.Imagenologia, TiposSolicitudExterna.Estudio, "/api/solicitudes", "/api/solicitudes/{folio}",
            (folio, clave) => Sobres.Crear("solicitudEstudio", new
            {
                // Imagenología exige que moduloOrigen sea igual al módulo del token de servicio (HOS).
                moduloOrigen = Modulos.PisoHospitalario,
                claveOrigen = clave,
                folioReferencia = folio,
                pacienteUuid = h.PacienteUuid,
                estudio = request.Estudio,
                prioridad,
                medicoSolicitanteUuid = usuario.PersonalUuid,
                indicaciones = $"Habitación {h.Cama?.Habitacion?.Numero}, cama {h.Cama?.Numero}. {request.Indicaciones}"
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>CU 41: solicitar intervención de Trabajo Social (TS-2).</summary>
public sealed record SolicitarTrabajoSocialCommand(string FolioHospitalizacion, string TipoIntervencion, string Motivo, string? Prioridad) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarTrabajoSocialHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarTrabajoSocialCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(SolicitarTrabajoSocialCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.TipoIntervencion, SolicitudesTrabajoSocial.TiposIntervencion, "tipoIntervencion");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Motivo), "MOTIVO_REQUERIDO", "Escribe el motivo.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var solicitud = await solicitudes.CrearYEnviarAsync(
            SolicitudesTrabajoSocial.Crear(h, usuario.PersonalUuid, request.TipoIntervencion, request.Motivo, prioridad), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

/// <summary>CU 47: solicitar a Consulta Externa la cita de seguimiento (CE-1, propuesta de PH).</summary>
public sealed record SolicitarCitaSeguimientoCommand(string FolioHospitalizacion, string Especialidad, DateOnly FechaSugerida, string? Motivo) : IRequest<SolicitudExternaDto>;

public sealed class SolicitarCitaSeguimientoHandler(IPisoEscritura db, IUsuarioActual usuario, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<SolicitarCitaSeguimientoCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(SolicitarCitaSeguimientoCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Especialidad), "ESPECIALIDAD_REQUERIDA", "Indica la especialidad.");
        Busquedas.ValidarCatalogo(request.Especialidad, EspecialidadesConsultaExterna.Todas, "especialidad");
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);

        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Cita, Modulos.ConsultaExterna, TiposSolicitudExterna.Cita, "/api/externa/v1/solicitudes-cita", "/api/externa/v1/solicitudes-cita/{folio}",
            (folio, _) => Sobres.Crear("solicitudCita", new
            {
                moduloOrigen = Modulos.PisoHospitalario,
                folioReferencia = folio,
                pacienteUuid = h.PacienteUuid,
                medicoSolicitanteUuid = usuario.PersonalUuid,
                especialidad = request.Especialidad,
                fechaSugerida = request.FechaSugerida,
                motivo = request.Motivo ?? "Seguimiento después del alta"
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

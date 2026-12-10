using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>Arma la solicitud TS-2 de Trabajo Social (CU 41, CU 45 y CU 49).</summary>
public static class SolicitudesTrabajoSocial
{
    public static readonly string[] TiposIntervencion =
    {
        "SIN_RESPONSABLE", "PROBLEMA_ECONOMICO", "TRASLADO", "EQUIPO_MEDICO_CASA", "PACIENTE_NO_IDENTIFICADO",
        "SOSPECHA_ABANDONO_VIOLENCIA", "SEGUIMIENTO_ALTA", "DEFUNCION", "OTRO"
    };

    public static NuevaSolicitudExterna Crear(Hospitalizacion h, Guid? solicitanteUuid, string tipoIntervencion, string motivo, string prioridad) =>
        new(PrefijosFolio.TrabajoSocial, Modulos.TrabajoSocial, TiposSolicitudExterna.TrabajoSocial,
            "/api/solicitudes-intervencion", "/api/solicitudes-intervencion/{folio}",
            (folio, _) => Sobres.Crear("solicitudIntervencion", new
            {
                moduloOrigen = Modulos.PisoHospitalario,
                folioReferencia = folio,
                pacienteUuid = h.PacienteUuid,
                solicitanteUuid,
                tipoIntervencion,
                motivo,
                prioridad,
                habitacion = h.Cama?.Habitacion?.Numero,
                cama = h.Cama?.Numero
            }),
            h.Id, h.PacienteUuid);
}

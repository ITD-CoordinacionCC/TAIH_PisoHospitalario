using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.SolicitudesExternas;

/// <summary>
/// CU 48 (y CU 10 al final de la estancia): enviar a Expediente el historial clínico de piso o el resumen de la estancia (EXP-5).
/// El contenido lleva signosVitales y diagnosticos como los pidió Expediente.
/// </summary>
public sealed record EnviarDocumentoExpedienteCommand(string FolioHospitalizacion, string TipoDocumento) : IRequest<SolicitudExternaDto>;

public sealed class EnviarDocumentoExpedienteHandler(IPisoEscritura db, IUsuarioActual usuario, IReloj reloj, IServicioSolicitudesExternas solicitudes)
    : IRequestHandler<EnviarDocumentoExpedienteCommand, SolicitudExternaDto>
{
    public async Task<SolicitudExternaDto> Handle(EnviarDocumentoExpedienteCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.TipoDocumento, new[] { "HISTORIAL_CLINICO_PISO", "RESUMEN_ESTANCIA" }, "tipoDocumento");
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);

        var ultimoSigno = await db.SignosVitales.Where(s => s.HospitalizacionId == h.Id).OrderByDescending(s => s.FechaToma).FirstOrDefaultAsync(ct);
        var notas = await db.NotasHistorial.Include(n => n.Diagnosticos).Where(n => n.HospitalizacionId == h.Id)
            .OrderBy(n => n.Fecha).ToListAsync(ct);
        var diagnosticos = notas.SelectMany(n => n.Diagnosticos)
            .GroupBy(d => d.CodigoCie10).Select(g => g.Last())
            .Select(d => new { codigoCie10 = d.CodigoCie10, descripcion = d.Descripcion, tipo = d.Tipo, certeza = d.Certeza })
            .ToList();
        object? signos = ultimoSigno is null ? null : new
        {
            pesoKg = ultimoSigno.PesoKg, tallaCm = ultimoSigno.TallaCm,
            presionSistolica = ultimoSigno.PresionSistolica, presionDiastolica = ultimoSigno.PresionDiastolica,
            frecuenciaCardiaca = ultimoSigno.FrecuenciaCardiaca, frecuenciaRespiratoria = ultimoSigno.FrecuenciaRespiratoria,
            temperaturaC = ultimoSigno.TemperaturaC, saturacionO2 = ultimoSigno.SaturacionO2, fechaToma = ultimoSigno.FechaToma
        };

        object contenido = request.TipoDocumento == "RESUMEN_ESTANCIA"
            ? new
            {
                fechaIngreso = h.FechaIngreso, fechaEgreso = h.FechaEgreso, signosVitales = signos, diagnosticos,
                resumen = h.ResumenAlta, indicacionesCasa = h.IndicacionesCasa
            }
            : new
            {
                habitacion = h.Cama?.Habitacion?.Numero, cama = h.Cama?.Numero, signosVitales = signos, diagnosticos,
                evolucion = string.Join("\n", notas.Select(n => $"{n.Fecha:yyyy-MM-dd HH:mm} {n.Evolucion}"))
            };

        // Formato confirmado por Expediente: nota médica de evolución (historial) o sin tipoNota (resumen de estancia).
        var tipoNota = request.TipoDocumento == "HISTORIAL_CLINICO_PISO" ? "EVOLUCION" : null;
        var solicitud = await solicitudes.CrearYEnviarAsync(new NuevaSolicitudExterna(
            PrefijosFolio.Documento, Modulos.Expediente, TiposSolicitudExterna.Documento, "/api/documentos-clinicos", null,
            (folio, _) => Sobres.Crear("documentoClinico", new
            {
                moduloOrigen = Modulos.PisoHospitalario,
                folioReferencia = folio,
                pacienteUuid = h.PacienteUuid,
                tipoDocumento = "NOTA_MEDICA",
                tipoNota,
                autorPersonalUuid = usuario.PersonalUuid,
                fechaHora = reloj.Ahora,
                contenido
            }),
            h.Id, h.PacienteUuid), ct);
        return SolicitudExternaDto.Desde(solicitud);
    }
}

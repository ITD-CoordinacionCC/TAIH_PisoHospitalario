using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Medicamentos;

public sealed record PrescripcionDto(
    Guid Id, string ClaveMedicamento, string NombreMedicamento, string Dosis, string ViaAdministracion,
    int FrecuenciaHoras, int? DuracionDias, DateTime FechaInicio, string Estado);

public sealed record DosisProgramadaDto(
    Guid PrescripcionId, string Habitacion, string Cama, string NombreMedicamento, string Dosis, string ViaAdministracion, DateTime Hora, bool Registrada);

public sealed record AdministracionDto(Guid Id, Guid PrescripcionId, DateTime Fecha, bool Aplicado, string? MotivoNoAplicado);

/// <summary>CU 18: prescribir un medicamento. La clave sale del catálogo de Farmacia (FAR-1).</summary>
public sealed record PrescribirMedicamentoCommand(
    string FolioHospitalizacion, string ClaveMedicamento, string NombreMedicamento, string Dosis, string ViaAdministracion,
    int FrecuenciaHoras, int? DuracionDias, DateTime? FechaInicio) : IRequest<PrescripcionDto>;

public sealed class PrescribirMedicamentoHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<PrescribirMedicamentoCommand, PrescripcionDto>
{
    public static readonly string[] Vias = { "ORAL", "INTRAVENOSA", "INTRAMUSCULAR", "SUBCUTANEA", "TOPICA", "INHALADA", "SUBLINGUAL", "RECTAL" };

    public async Task<PrescripcionDto> Handle(PrescribirMedicamentoCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.ClaveMedicamento), "CLAVE_REQUERIDA", "Indica la clave del medicamento.");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Dosis), "DOSIS_REQUERIDA", "Indica la dosis.");
        Busquedas.ValidarCatalogo(request.ViaAdministracion, Vias, "viaAdministracion");
        Busquedas.Validar(request.FrecuenciaHoras is > 0 and <= 72, "FRECUENCIA_NO_VALIDA", "La frecuencia va de 1 a 72 horas.");
        Busquedas.Validar(request.DuracionDias is null or > 0, "DURACION_NO_VALIDA", "La duración debe ser mayor a cero o vacía.");
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var prescripcion = new Prescripcion
        {
            HospitalizacionId = h.Id, MedicoUuid = usuario.PersonalUuid, ClaveMedicamento = request.ClaveMedicamento,
            NombreMedicamento = request.NombreMedicamento, Dosis = request.Dosis, ViaAdministracion = request.ViaAdministracion,
            FrecuenciaHoras = request.FrecuenciaHoras, DuracionDias = request.DuracionDias,
            FechaInicio = request.FechaInicio ?? reloj.Ahora, Estado = EstadosIndicacion.Activa
        };
        db.Prescripciones.Add(prescripcion);
        await db.SaveChangesAsync(ct);
        return Mapear(prescripcion);
    }

    internal static PrescripcionDto Mapear(Prescripcion p) => new(p.Id, p.ClaveMedicamento, p.NombreMedicamento, p.Dosis,
        p.ViaAdministracion, p.FrecuenciaHoras, p.DuracionDias, p.FechaInicio, p.Estado);
}

/// <summary>CU 18: medicamentos prescritos de una hospitalización.</summary>
public sealed record ConsultarPrescripcionesQuery(string FolioHospitalizacion) : IRequest<IReadOnlyList<PrescripcionDto>>;

public sealed class ConsultarPrescripcionesHandler(IPisoLectura db) : IRequestHandler<ConsultarPrescripcionesQuery, IReadOnlyList<PrescripcionDto>>
{
    public async Task<IReadOnlyList<PrescripcionDto>> Handle(ConsultarPrescripcionesQuery request, CancellationToken ct)
    {
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        var lista = await db.Prescripciones.AsNoTracking().Where(p => p.HospitalizacionId == h.Id).OrderByDescending(p => p.FechaInicio).ToListAsync(ct);
        return lista.Select(PrescribirMedicamentoHandler.Mapear).ToList();
    }
}

/// <summary>CU 21: horario de medicación de un turno (las dosis que tocan entre inicio y fin).</summary>
public sealed record ConsultarHorarioMedicacionQuery(DateTime Desde, DateTime Hasta) : IRequest<IReadOnlyList<DosisProgramadaDto>>;

public sealed class ConsultarHorarioMedicacionHandler(IPisoLectura db) : IRequestHandler<ConsultarHorarioMedicacionQuery, IReadOnlyList<DosisProgramadaDto>>
{
    public async Task<IReadOnlyList<DosisProgramadaDto>> Handle(ConsultarHorarioMedicacionQuery request, CancellationToken ct)
    {
        Busquedas.Validar(request.Hasta > request.Desde && (request.Hasta - request.Desde).TotalHours <= 24,
            "RANGO_NO_VALIDO", "El rango debe ser de máximo 24 horas.");

        var activas = await (from p in db.Prescripciones.AsNoTracking()
                             join h in db.Hospitalizaciones.AsNoTracking() on p.HospitalizacionId equals h.Id
                             where p.Estado == EstadosIndicacion.Activa && h.Estado == EstadosHospitalizacion.Hospitalizado
                             select new { p, Habitacion = h.Cama!.Habitacion!.Numero, Cama = h.Cama.Numero })
            .ToListAsync(ct);
        var ids = activas.Select(a => a.p.Id).ToList();
        var registradas = await db.AdministracionesMedicamento.AsNoTracking()
            .Where(a => ids.Contains(a.PrescripcionId) && a.Fecha >= request.Desde.AddHours(-1) && a.Fecha < request.Hasta.AddHours(1))
            .ToListAsync(ct);

        var horario = new List<DosisProgramadaDto>();
        foreach (var a in activas)
        {
            var fin = a.p.DuracionDias is { } dias ? a.p.FechaInicio.AddDays(dias) : DateTime.MaxValue;
            for (var hora = a.p.FechaInicio; hora < request.Hasta && hora < fin; hora = hora.AddHours(a.p.FrecuenciaHoras))
            {
                if (hora < request.Desde) continue;
                var dosis = hora;
                var registrada = registradas.Any(r => r.PrescripcionId == a.p.Id && Math.Abs((r.Fecha - dosis).TotalMinutes) <= 60);
                horario.Add(new DosisProgramadaDto(a.p.Id, a.Habitacion, a.Cama, a.p.NombreMedicamento, a.p.Dosis, a.p.ViaAdministracion, hora, registrada));
            }
        }
        return horario.OrderBy(d => d.Hora).ThenBy(d => d.Habitacion).ThenBy(d => d.Cama).ToList();
    }
}

/// <summary>CU 22 (dosis aplicada) y CU 23 (dosis no aplicada, con motivo).</summary>
public sealed record RegistrarAdministracionCommand(Guid PrescripcionId, bool Aplicado, string? MotivoNoAplicado, DateTime? Fecha) : IRequest<AdministracionDto>;

public sealed class RegistrarAdministracionHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarAdministracionCommand, AdministracionDto>
{
    public async Task<AdministracionDto> Handle(RegistrarAdministracionCommand request, CancellationToken ct)
    {
        if (!request.Aplicado)
            Busquedas.Validar(!string.IsNullOrWhiteSpace(request.MotivoNoAplicado), "MOTIVO_REQUERIDO", "Indica por qué no se aplicó.");
        var prescripcion = await db.Prescripciones.FirstOrDefaultAsync(p => p.Id == request.PrescripcionId, ct)
            ?? throw new NoEncontradoException("PRESCRIPCION_NO_ENCONTRADA", "No existe esa prescripción.");
        if (prescripcion.Estado != EstadosIndicacion.Activa)
            throw new ConflictoException("PRESCRIPCION_NO_ACTIVA", "La prescripción no está activa.");

        var registro = new AdministracionMedicamento
        {
            PrescripcionId = prescripcion.Id, EnfermeraUuid = usuario.PersonalUuid, Fecha = request.Fecha ?? reloj.Ahora,
            Aplicado = request.Aplicado, MotivoNoAplicado = request.Aplicado ? null : request.MotivoNoAplicado
        };
        db.AdministracionesMedicamento.Add(registro);
        await db.SaveChangesAsync(ct);
        return new AdministracionDto(registro.Id, registro.PrescripcionId, registro.Fecha, registro.Aplicado, registro.MotivoNoAplicado);
    }
}

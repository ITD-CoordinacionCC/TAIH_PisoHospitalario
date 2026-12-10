using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Reportes;

public sealed record ConteoDto(string Clave, int Total);

public sealed record AlertaDto(string Habitacion, string Cama, DateTime FechaToma, string Alertas);

public sealed record TableroDto(
    IReadOnlyList<ConteoDto> CamasPorEstado, int PacientesHospitalizados, int SolicitudesCamaPendientes,
    int PedidosSinEnviar, IReadOnlyList<AlertaDto> AlertasUltimas24Horas);

public sealed record OcupacionHabitacionDto(string Habitacion, int Camas, int Ocupadas);

public sealed record OcupacionDto(int TotalCamas, int Ocupadas, int Libres, decimal PorcentajeOcupacion, IReadOnlyList<OcupacionHabitacionDto> PorHabitacion);

/// <summary>CU 50 (tentativo): tablero de la planta. Lee de la réplica.</summary>
public sealed record ConsultarTableroQuery : IRequest<TableroDto>;

public sealed class ConsultarTableroHandler(IPisoLectura db, IReloj reloj) : IRequestHandler<ConsultarTableroQuery, TableroDto>
{
    public async Task<TableroDto> Handle(ConsultarTableroQuery request, CancellationToken ct)
    {
        var camas = await db.Camas.AsNoTracking().Where(c => c.Activa).GroupBy(c => c.Estado)
            .Select(g => new ConteoDto(g.Key, g.Count())).ToListAsync(ct);
        var desde = reloj.Ahora.AddHours(-24);
        var alertas = await (from s in db.SignosVitales.AsNoTracking()
                             join h in db.Hospitalizaciones.AsNoTracking() on s.HospitalizacionId equals h.Id
                             where s.FueraDeRango && s.FechaToma >= desde && h.Estado == EstadosHospitalizacion.Hospitalizado
                             orderby s.FechaToma descending
                             select new AlertaDto(h.Cama!.Habitacion!.Numero, h.Cama.Numero, s.FechaToma, s.Alertas ?? string.Empty))
            .ToListAsync(ct);

        return new TableroDto(
            camas,
            await db.Hospitalizaciones.CountAsync(h => h.Estado == EstadosHospitalizacion.Hospitalizado, ct),
            await db.ReservasCama.CountAsync(r => r.Estado == EstadosReserva.Solicitada, ct),
            await db.SolicitudesExternas.CountAsync(s => s.EstadoEnvio == EstadosEnvio.Pendiente, ct),
            alertas);
    }
}

/// <summary>CU 52: reporte de ocupación de camas. Lee de la réplica.</summary>
public sealed record ConsultarOcupacionQuery : IRequest<OcupacionDto>;

public sealed class ConsultarOcupacionHandler(IPisoLectura db) : IRequestHandler<ConsultarOcupacionQuery, OcupacionDto>
{
    public async Task<OcupacionDto> Handle(ConsultarOcupacionQuery request, CancellationToken ct)
    {
        var camas = await db.Camas.AsNoTracking().Where(c => c.Activa)
            .Select(c => new { Habitacion = c.Habitacion!.Numero, c.Estado }).ToListAsync(ct);
        var total = camas.Count;
        var ocupadas = camas.Count(c => c.Estado == EstadosCama.Ocupada);
        var libres = camas.Count(c => c.Estado == EstadosCama.Libre);
        var porHabitacion = camas.GroupBy(c => c.Habitacion).OrderBy(g => g.Key)
            .Select(g => new OcupacionHabitacionDto(g.Key, g.Count(), g.Count(c => c.Estado == EstadosCama.Ocupada))).ToList();
        var porcentaje = total == 0 ? 0 : Math.Round(ocupadas * 100m / total, 1);
        return new OcupacionDto(total, ocupadas, libres, porcentaje, porHabitacion);
    }
}

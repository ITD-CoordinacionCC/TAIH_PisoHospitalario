using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>PH-4 y CU 51: pacientes hospitalizados (censo) y ubicación de un paciente. Lee de la réplica.</summary>
public sealed record ConsultarHospitalizacionesQuery(Guid? PacienteUuid, DateOnly? Fecha) : IRequest<IReadOnlyList<HospitalizacionDto>>;

public sealed class ConsultarHospitalizacionesHandler(IPisoLectura db)
    : IRequestHandler<ConsultarHospitalizacionesQuery, IReadOnlyList<HospitalizacionDto>>
{
    public async Task<IReadOnlyList<HospitalizacionDto>> Handle(ConsultarHospitalizacionesQuery request, CancellationToken ct)
    {
        var consulta = db.Hospitalizaciones.AsNoTracking()
            .Include(h => h.Cama).ThenInclude(c => c!.Habitacion)
            .Include(h => h.ReservaCama)
            .AsQueryable();

        if (request.PacienteUuid is { } paciente)
            consulta = consulta.Where(h => h.PacienteUuid == paciente);

        if (request.Fecha is { } fecha)
        {
            // Censo de un día: los que estuvieron internados en algún momento de ese día.
            var inicio = fecha.ToDateTime(TimeOnly.MinValue);
            var fin = inicio.AddDays(1);
            consulta = consulta.Where(h => h.FechaIngreso < fin && (h.FechaEgreso == null || h.FechaEgreso >= inicio));
        }
        else
        {
            // Sin fecha: solo los que están internados ahora. Si el paciente no está en piso, la lista sale vacía.
            consulta = consulta.Where(h => h.Estado == EstadosHospitalizacion.Hospitalizado);
        }

        var lista = await consulta.OrderBy(h => h.Cama!.Habitacion!.Numero).ThenBy(h => h.Cama!.Numero).ToListAsync(ct);
        return lista.Select(HospitalizacionDto.Desde).ToList();
    }
}

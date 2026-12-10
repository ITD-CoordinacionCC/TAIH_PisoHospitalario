using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Camas;

/// <summary>PH-3 y CU 4: consultar mapa y disponibilidad de camas. Lee de la réplica.</summary>
public sealed record ConsultarCamasQuery(string? Estado) : IRequest<IReadOnlyList<CamaDto>>;

public sealed class ConsultarCamasHandler(IPisoLectura db) : IRequestHandler<ConsultarCamasQuery, IReadOnlyList<CamaDto>>
{
    public async Task<IReadOnlyList<CamaDto>> Handle(ConsultarCamasQuery request, CancellationToken ct)
    {
        if (request.Estado is not null) Busquedas.ValidarCatalogo(request.Estado, EstadosCama.Todos, "estado");

        return await db.Camas.AsNoTracking()
            .Where(c => c.Activa && (request.Estado == null || c.Estado == request.Estado))
            .OrderBy(c => c.Habitacion!.Numero).ThenBy(c => c.Numero)
            .Select(c => new CamaDto(c.Habitacion!.Numero, c.Numero, c.Estado))
            .ToListAsync(ct);
    }
}

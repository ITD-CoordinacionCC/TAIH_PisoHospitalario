using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;

namespace PisoHospitalario.Application.CasosDeUso.Reservas;

/// <summary>PH-2: consultar una solicitud de cama por su folio.</summary>
public sealed record ConsultarReservaQuery(string FolioReserva) : IRequest<ReservaCamaDto>;

public sealed class ConsultarReservaHandler(IPisoLectura db) : IRequestHandler<ConsultarReservaQuery, ReservaCamaDto>
{
    public async Task<ReservaCamaDto> Handle(ConsultarReservaQuery request, CancellationToken ct)
    {
        var reserva = await db.ReservasCama.AsNoTracking().Include(r => r.Cama).ThenInclude(c => c!.Habitacion)
            .FirstOrDefaultAsync(r => r.FolioReserva == request.FolioReserva, ct)
            ?? throw new NoEncontradoException("RESERVA_NO_ENCONTRADA", "No existe una reserva con ese folio.");
        return ReservaCamaDto.Desde(reserva);
    }
}

/// <summary>CU 2: lista de solicitudes de cama para el personal de piso (por defecto, las que esperan cama).</summary>
public sealed record ConsultarReservasQuery(string? Estado) : IRequest<IReadOnlyList<ReservaCamaDto>>;

public sealed class ConsultarReservasHandler(IPisoLectura db) : IRequestHandler<ConsultarReservasQuery, IReadOnlyList<ReservaCamaDto>>
{
    public async Task<IReadOnlyList<ReservaCamaDto>> Handle(ConsultarReservasQuery request, CancellationToken ct)
    {
        var estado = request.Estado ?? Domain.Constantes.EstadosReserva.Solicitada;
        var reservas = await db.ReservasCama.AsNoTracking().Include(r => r.Cama).ThenInclude(c => c!.Habitacion)
            .Where(r => r.Estado == estado)
            .OrderByDescending(r => r.Prioridad).ThenBy(r => r.FechaSolicitud)
            .ToListAsync(ct);
        return reservas.Select(ReservaCamaDto.Desde).ToList();
    }
}

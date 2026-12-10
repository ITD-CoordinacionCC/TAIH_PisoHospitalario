using MediatR;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Reservas;

/// <summary>CU 5: asignar una cama libre a una solicitud.</summary>
public sealed record AsignarCamaCommand(string FolioReserva, string Cama) : IRequest<ReservaCamaDto>;

public sealed class AsignarCamaHandler(IPisoEscritura db, IReloj reloj) : IRequestHandler<AsignarCamaCommand, ReservaCamaDto>
{
    public async Task<ReservaCamaDto> Handle(AsignarCamaCommand request, CancellationToken ct)
    {
        var reserva = await Ingresos.BuscarReservaAsync(db, request.FolioReserva, ct)
            ?? throw new NoEncontradoException("RESERVA_NO_ENCONTRADA", "No existe una reserva con ese folio.");
        if (reserva.Estado != EstadosReserva.Solicitada)
            throw new ConflictoException("ESTADO_NO_PERMITE_ASIGNAR", $"La reserva está en estado {reserva.Estado}.");

        var cama = await db.CamaPorNumeroAsync(request.Cama, ct);
        Ingresos.AsignarCama(reserva, cama, reloj.Ahora);
        await db.SaveChangesAsync(ct);
        return ReservaCamaDto.Desde(reserva);
    }
}

/// <summary>CU 2: rechazar una solicitud de cama.</summary>
public sealed record RechazarReservaCommand(string FolioReserva, string Motivo) : IRequest<ReservaCamaDto>;

public sealed class RechazarReservaHandler(IPisoEscritura db) : IRequestHandler<RechazarReservaCommand, ReservaCamaDto>
{
    public async Task<ReservaCamaDto> Handle(RechazarReservaCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Motivo), "MOTIVO_REQUERIDO", "Indica el motivo del rechazo.");
        var reserva = await Ingresos.BuscarReservaAsync(db, request.FolioReserva, ct)
            ?? throw new NoEncontradoException("RESERVA_NO_ENCONTRADA", "No existe una reserva con ese folio.");
        if (reserva.Estado is not (EstadosReserva.Solicitada or EstadosReserva.Asignada))
            throw new ConflictoException("ESTADO_NO_PERMITE_RECHAZAR", $"La reserva está en estado {reserva.Estado}.");

        if (reserva.Cama is not null) reserva.Cama.Estado = EstadosCama.Libre;
        reserva.Estado = EstadosReserva.Rechazada;
        reserva.MotivoRechazo = request.Motivo;
        await db.SaveChangesAsync(ct);
        return ReservaCamaDto.Desde(reserva);
    }
}

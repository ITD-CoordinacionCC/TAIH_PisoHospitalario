using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.Reservas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>CU 3: registrar el ingreso del paciente a piso cuando llega a la cama asignada.</summary>
public sealed record RegistrarIngresoCommand(string FolioReserva) : IRequest<HospitalizacionDto>;

public sealed class RegistrarIngresoHandler(IPisoEscritura db, IGeneradorFolios folios, IReloj reloj, IClienteModulos cliente)
    : IRequestHandler<RegistrarIngresoCommand, HospitalizacionDto>
{
    public async Task<HospitalizacionDto> Handle(RegistrarIngresoCommand request, CancellationToken ct)
    {
        var reserva = await db.ReservasCama.Include(r => r.Cama).ThenInclude(c => c!.Habitacion)
            .FirstOrDefaultAsync(r => r.FolioReserva == request.FolioReserva, ct)
            ?? throw new NoEncontradoException("RESERVA_NO_ENCONTRADA", "No existe una reserva con ese folio.");

        // Expediente es dueño del paciente. Si responde 404, el paciente no existe;
        // si no responde, el caso de uso sigue (sección 7 del contrato).
        var paciente = await cliente.ConsultarAsync(Modulos.Expediente, $"/api/pacientes/{reserva.PacienteUuid}", ct);
        if (paciente.Disponible && paciente.Status == 404)
            throw new NoEncontradoException("PACIENTE_NO_ENCONTRADO", "Expediente Clínico no tiene un paciente con ese UUID.");

        var hospitalizacion = await Ingresos.IngresarAsync(db, folios, reserva, reloj.Ahora, ct);
        hospitalizacion.ReservaCama = reserva;
        hospitalizacion.Cama = reserva.Cama;
        await db.SaveChangesAsync(ct);
        return HospitalizacionDto.Desde(hospitalizacion);
    }
}

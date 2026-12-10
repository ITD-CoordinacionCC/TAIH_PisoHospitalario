using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.CasosDeUso.Reservas;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>PH-5 y CU 3: Quirófano entrega al paciente al terminar la cirugía.</summary>
public sealed record RecibirIngresoPostoperatorioCommand(
    string ModuloOrigen,
    Guid? ClaveOrigen,
    string FolioReferencia,
    string? FolioReserva,
    Guid PacienteUuid,
    string ProcedimientoRealizado,
    string? TipoAnestesia,
    DateTime? HoraSalidaSala,
    string? IndicacionesPostoperatorias,
    Guid? EntregadoPorUuid) : IRequest<Resultado<IngresoPostoperatorioCreadoDto>>;

public sealed class RecibirIngresoPostoperatorioHandler(IPisoEscritura db, IGeneradorFolios folios, IReloj reloj)
    : IRequestHandler<RecibirIngresoPostoperatorioCommand, Resultado<IngresoPostoperatorioCreadoDto>>
{
    public async Task<Resultado<IngresoPostoperatorioCreadoDto>> Handle(RecibirIngresoPostoperatorioCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.ModuloOrigen, Modulos.Todos, "moduloOrigen");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.FolioReferencia), "FOLIO_REFERENCIA_REQUERIDO", "folioReferencia es obligatorio.");
        Busquedas.Validar(request.PacienteUuid != Guid.Empty, "PACIENTE_REQUERIDO", "pacienteUuid es obligatorio.");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.ProcedimientoRealizado), "PROCEDIMIENTO_REQUERIDO", "procedimientoRealizado es obligatorio.");

        // Pedido repetido: por moduloOrigen + claveOrigen.
        var existente = await db.IngresosPostoperatorios.FirstOrDefaultAsync(i => i.ModuloOrigen == request.ModuloOrigen && (request.ClaveOrigen != null
            ? i.ClaveOrigen == request.ClaveOrigen
            : i.ClaveOrigen == null && i.FolioReferencia == request.FolioReferencia && i.PacienteUuid == request.PacienteUuid), ct);
        if (existente is not null)
            return new Resultado<IngresoPostoperatorioCreadoDto>(new(existente.FolioIngreso, existente.Estado), Creado: false);

        var ahora = reloj.Ahora;
        Guid? reservaId = null;
        Hospitalizacion? hospitalizacion;

        if (request.FolioReserva is not null)
        {
            var reserva = await Ingresos.BuscarReservaAsync(db, request.FolioReserva, ct)
                ?? throw new NoEncontradoException("RESERVA_NO_ENCONTRADA", "No existe una reserva con ese folio.");
            if (reserva.Estado == EstadosReserva.Rechazada)
                throw new ConflictoException("RESERVA_RECHAZADA", "La reserva de cama fue rechazada.");
            reservaId = reserva.Id;

            if (reserva.Estado == EstadosReserva.PacienteIngresado)
            {
                hospitalizacion = await db.Hospitalizaciones.FirstOrDefaultAsync(h => h.ReservaCamaId == reserva.Id, ct);
            }
            else
            {
                // Si la reserva aún no tiene cama, se toma la primera libre; si no hay, el paciente espera cama.
                if (reserva.Estado == EstadosReserva.Solicitada)
                {
                    var libre = await db.Camas.Include(c => c.Habitacion)
                        .Where(c => c.Activa && c.Estado == EstadosCama.Libre)
                        .OrderBy(c => c.Habitacion!.Numero).ThenBy(c => c.Numero)
                        .FirstOrDefaultAsync(ct);
                    if (libre is not null) Ingresos.AsignarCama(reserva, libre, ahora);
                }
                hospitalizacion = reserva.Estado == EstadosReserva.Asignada
                    ? await Ingresos.IngresarAsync(db, folios, reserva, ahora, ct)
                    : null;
            }
        }
        else
        {
            // Paciente que ya estaba internado en piso: regresa a su cama.
            hospitalizacion = await db.Hospitalizaciones.FirstOrDefaultAsync(
                h => h.PacienteUuid == request.PacienteUuid && h.Estado == EstadosHospitalizacion.Hospitalizado, ct)
                ?? throw new NoEncontradoException("PACIENTE_NO_HOSPITALIZADO", "El paciente no está internado en piso.");
        }

        var ingreso = new IngresoPostoperatorio
        {
            FolioIngreso = await folios.SiguienteAsync(PrefijosFolio.IngresoPostoperatorio, ct),
            ModuloOrigen = request.ModuloOrigen,
            ClaveOrigen = request.ClaveOrigen,
            FolioReferencia = request.FolioReferencia,
            ReservaCamaId = reservaId,
            HospitalizacionId = hospitalizacion?.Id,
            PacienteUuid = request.PacienteUuid,
            ProcedimientoRealizado = request.ProcedimientoRealizado,
            TipoAnestesia = request.TipoAnestesia,
            HoraSalidaSala = request.HoraSalidaSala,
            IndicacionesPostoperatorias = request.IndicacionesPostoperatorias,
            EntregadoPorUuid = request.EntregadoPorUuid,
            Estado = "RECIBIDO",
            FechaRegistro = ahora
        };
        db.IngresosPostoperatorios.Add(ingreso);
        await db.SaveChangesAsync(ct);

        return new Resultado<IngresoPostoperatorioCreadoDto>(new(ingreso.FolioIngreso, ingreso.Estado), Creado: true);
    }
}

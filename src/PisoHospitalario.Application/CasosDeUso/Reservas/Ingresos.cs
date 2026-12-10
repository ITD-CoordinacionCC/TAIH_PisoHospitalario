using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Reservas;

/// <summary>Reglas que comparten el CU 3, el CU 5 y PH-5.</summary>
internal static class Ingresos
{
    /// <summary>Asigna una cama libre a una reserva (CU 5).</summary>
    public static void AsignarCama(ReservaCama reserva, Cama cama, DateTime ahora)
    {
        if (cama.Estado != EstadosCama.Libre)
            throw new ConflictoException("CAMA_NO_DISPONIBLE", $"La cama {cama.Numero} no está libre.");
        cama.Estado = EstadosCama.Ocupada;
        reserva.CamaId = cama.Id;
        reserva.Cama = cama;
        reserva.Estado = EstadosReserva.Asignada;
        reserva.FechaAsignacion = ahora;
    }

    /// <summary>El paciente llega a su cama: se crea la hospitalización (CU 3).</summary>
    public static async Task<Hospitalizacion> IngresarAsync(IPisoEscritura db, IGeneradorFolios folios, ReservaCama reserva, DateTime ahora, CancellationToken ct)
    {
        if (reserva.Estado != EstadosReserva.Asignada || reserva.CamaId is null)
            throw new ConflictoException("RESERVA_SIN_CAMA", "La reserva todavía no tiene cama asignada.");

        var hospitalizacion = new Hospitalizacion
        {
            FolioHospitalizacion = await folios.SiguienteAsync(PrefijosFolio.Hospitalizacion, ct),
            ReservaCamaId = reserva.Id,
            PacienteUuid = reserva.PacienteUuid,
            CamaId = reserva.CamaId.Value,
            Servicio = reserva.Servicio,
            FechaIngreso = ahora,
            Estado = EstadosHospitalizacion.Hospitalizado
        };
        db.Hospitalizaciones.Add(hospitalizacion);
        reserva.Estado = EstadosReserva.PacienteIngresado;
        reserva.FechaIngreso = ahora;
        return hospitalizacion;
    }

    public static Task<ReservaCama?> BuscarReservaAsync(IPisoEscritura db, string folioReserva, CancellationToken ct) =>
        db.ReservasCama.Include(r => r.Cama).ThenInclude(c => c!.Habitacion)
            .FirstOrDefaultAsync(r => r.FolioReserva == folioReserva, ct);
}

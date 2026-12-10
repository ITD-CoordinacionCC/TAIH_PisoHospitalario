using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Reservas;

/// <summary>PH-1 y CU 2: recibir una solicitud de cama de Urgencias, Consulta Externa o Quirófano.</summary>
public sealed record SolicitarCamaCommand(
    string ModuloOrigen,
    Guid? ClaveOrigen,
    string FolioReferencia,
    Guid PacienteUuid,
    string Servicio,
    DateTime FechaIngresoEstimada,
    Guid? MedicoSolicitanteUuid,
    string? DiagnosticoIngreso,
    string? Motivo,
    string? Prioridad) : IRequest<Resultado<ReservaCamaCreadaDto>>;

public sealed class SolicitarCamaHandler(IPisoEscritura db, IGeneradorFolios folios, IReloj reloj)
    : IRequestHandler<SolicitarCamaCommand, Resultado<ReservaCamaCreadaDto>>
{
    public async Task<Resultado<ReservaCamaCreadaDto>> Handle(SolicitarCamaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.ModuloOrigen, Modulos.Todos, "moduloOrigen");
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.FolioReferencia) && request.FolioReferencia.Length <= 30,
            "FOLIO_REFERENCIA_NO_VALIDO", "folioReferencia es obligatorio y tiene máximo 30 caracteres.");
        Busquedas.Validar(request.PacienteUuid != Guid.Empty, "PACIENTE_REQUERIDO", "pacienteUuid es obligatorio.");
        Busquedas.ValidarCatalogo(request.Servicio, ServiciosCama.Todos, "servicio");
        Busquedas.Validar(request.FechaIngresoEstimada != default, "FECHA_REQUERIDA", "fechaIngresoEstimada es obligatoria.");
        var prioridad = request.Prioridad ?? Prioridades.Normal;
        Busquedas.ValidarCatalogo(prioridad, Prioridades.Todos, "prioridad");

        // Pedido repetido: por moduloOrigen + claveOrigen si viene; si no, por moduloOrigen + folioReferencia.
        var existente = await db.ReservasCama.Include(r => r.Cama).ThenInclude(c => c!.Habitacion)
            .FirstOrDefaultAsync(r => r.ModuloOrigen == request.ModuloOrigen && (request.ClaveOrigen != null
                ? r.ClaveOrigen == request.ClaveOrigen
                : r.ClaveOrigen == null && r.FolioReferencia == request.FolioReferencia), ct);
        if (existente is not null) return new Resultado<ReservaCamaCreadaDto>(Mapear(existente), Creado: false);

        if (await db.Hospitalizaciones.AnyAsync(h => h.PacienteUuid == request.PacienteUuid && h.Estado == EstadosHospitalizacion.Hospitalizado, ct))
            throw new ConflictoException("PACIENTE_YA_HOSPITALIZADO", "El paciente ya ocupa una cama en piso.");

        var reserva = new ReservaCama
        {
            FolioReserva = await folios.SiguienteAsync(PrefijosFolio.ReservaCama, ct),
            ModuloOrigen = request.ModuloOrigen,
            ClaveOrigen = request.ClaveOrigen,
            FolioReferencia = request.FolioReferencia,
            PacienteUuid = request.PacienteUuid,
            Servicio = request.Servicio,
            FechaIngresoEstimada = request.FechaIngresoEstimada,
            MedicoSolicitanteUuid = request.MedicoSolicitanteUuid,
            DiagnosticoIngreso = request.DiagnosticoIngreso,
            Motivo = request.Motivo,
            Prioridad = prioridad,
            Estado = EstadosReserva.Solicitada,
            FechaSolicitud = reloj.Ahora
        };
        db.ReservasCama.Add(reserva);
        await db.SaveChangesAsync(ct);

        return new Resultado<ReservaCamaCreadaDto>(Mapear(reserva), Creado: true);
    }

    private static ReservaCamaCreadaDto Mapear(ReservaCama r) =>
        new(r.FolioReserva, r.Servicio, r.Estado, r.Cama?.Habitacion?.Numero, r.Cama?.Numero);
}

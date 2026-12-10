using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Application.CasosDeUso.Camas;

/// <summary>CU 7: cambiar el estado de una cama (libre, en limpieza, en mantenimiento).</summary>
public sealed record CambiarEstadoCamaCommand(string Cama, string Estado) : IRequest<CamaDto>;

public sealed class CambiarEstadoCamaHandler(IPisoEscritura db) : IRequestHandler<CambiarEstadoCamaCommand, CamaDto>
{
    public async Task<CamaDto> Handle(CambiarEstadoCamaCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Estado, EstadosCama.Todos, "estado");
        Busquedas.Validar(request.Estado != EstadosCama.Ocupada, "ESTADO_NO_PERMITIDO",
            "Una cama solo pasa a OCUPADA al asignarla a un paciente.");

        var cama = await db.CamaPorNumeroAsync(request.Cama, ct);
        var tienePaciente = await db.Hospitalizaciones.AnyAsync(h => h.CamaId == cama.Id && h.Estado == EstadosHospitalizacion.Hospitalizado, ct)
            || await db.ReservasCama.AnyAsync(r => r.CamaId == cama.Id && r.Estado == EstadosReserva.Asignada, ct);
        if (tienePaciente)
            throw new ConflictoException("CAMA_OCUPADA", $"La cama {cama.Numero} tiene un paciente asignado.");

        cama.Estado = request.Estado;
        await db.SaveChangesAsync(ct);
        return new CamaDto(cama.Habitacion!.Numero, cama.Numero, cama.Estado);
    }
}

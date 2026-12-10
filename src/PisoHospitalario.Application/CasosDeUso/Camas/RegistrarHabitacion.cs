using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Camas;

/// <summary>CU 8: registrar una habitación y sus camas. Si la habitación ya existe, agrega las camas que falten.</summary>
public sealed record RegistrarHabitacionCommand(string Habitacion, IReadOnlyList<string> Camas) : IRequest<HabitacionDto>;

public sealed class RegistrarHabitacionHandler(IPisoEscritura db) : IRequestHandler<RegistrarHabitacionCommand, HabitacionDto>
{
    public async Task<HabitacionDto> Handle(RegistrarHabitacionCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Habitacion), "HABITACION_REQUERIDA", "Indica el número de habitación.");
        Busquedas.Validar(request.Camas is { Count: > 0 }, "CAMAS_REQUERIDAS", "Indica al menos una cama.");

        var habitacion = await db.Habitaciones.Include(h => h.Camas).FirstOrDefaultAsync(h => h.Numero == request.Habitacion, ct);
        if (habitacion is null)
        {
            habitacion = new Habitacion { Numero = request.Habitacion.Trim() };
            db.Habitaciones.Add(habitacion);
        }
        habitacion.Activa = true;

        foreach (var numero in request.Camas.Select(c => c.Trim()).Distinct())
        {
            var existente = await db.Camas.FirstOrDefaultAsync(c => c.Numero == numero, ct);
            if (existente is null)
            {
                habitacion.Camas.Add(new Cama { Numero = numero, Estado = EstadosCama.Libre });
            }
            else if (existente.HabitacionId != habitacion.Id)
            {
                throw new ConflictoException("CAMA_DUPLICADA", $"La cama {numero} ya pertenece a otra habitación.");
            }
            else
            {
                existente.Activa = true;
            }
        }

        await db.SaveChangesAsync(ct);
        return new HabitacionDto(habitacion.Numero,
            habitacion.Camas.Where(c => c.Activa).OrderBy(c => c.Numero)
                .Select(c => new CamaDto(habitacion.Numero, c.Numero, c.Estado)).ToList());
    }
}

/// <summary>CU 8: dar de baja una cama que ya no se usa.</summary>
public sealed record DarDeBajaCamaCommand(string Cama) : IRequest<Unit>;

public sealed class DarDeBajaCamaHandler(IPisoEscritura db) : IRequestHandler<DarDeBajaCamaCommand, Unit>
{
    public async Task<Unit> Handle(DarDeBajaCamaCommand request, CancellationToken ct)
    {
        var cama = await db.CamaPorNumeroAsync(request.Cama, ct);
        if (cama.Estado == EstadosCama.Ocupada)
            throw new ConflictoException("CAMA_OCUPADA", $"La cama {cama.Numero} está ocupada.");
        cama.Activa = false;
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

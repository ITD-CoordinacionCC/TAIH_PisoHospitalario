using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Infrastructure.Persistencia;

/// <summary>Crea o actualiza la base principal y carga habitaciones de ejemplo (solo para desarrollo).</summary>
public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(PisoEscrituraContext db, bool sembrar, CancellationToken ct = default)
    {
        // SQL Server: aplica las migraciones. InMemory (pruebas): crea el modelo directo.
        if (db.Database.IsRelational()) await db.Database.MigrateAsync(ct);
        else await db.Database.EnsureCreatedAsync(ct);
        if (!sembrar || await db.Habitaciones.AnyAsync(ct)) return;

        foreach (var numero in new[] { "201", "202", "203", "204", "205", "206" })
        {
            db.Habitaciones.Add(new Habitacion
            {
                Numero = numero,
                Camas = new List<Cama>
                {
                    new() { Numero = $"{numero}-A", Estado = EstadosCama.Libre },
                    new() { Numero = $"{numero}-B", Estado = EstadosCama.Libre }
                }
            });
        }
        await db.SaveChangesAsync(ct);
    }
}

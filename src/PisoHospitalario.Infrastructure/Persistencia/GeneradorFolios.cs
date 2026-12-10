using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Infrastructure.Persistencia;

/// <summary>Folios como PH-RC-2026-000001: prefijo, año y consecutivo (sección 6 del contrato).</summary>
public sealed class GeneradorFolios(IPisoEscritura db, IReloj reloj) : IGeneradorFolios
{
    public async Task<string> SiguienteAsync(string prefijo, CancellationToken cancellationToken)
    {
        var anio = reloj.Ahora.Year;
        var consecutivo = db.FoliosConsecutivos.Local.FirstOrDefault(f => f.Prefijo == prefijo && f.Anio == anio)
            ?? await db.FoliosConsecutivos.FirstOrDefaultAsync(f => f.Prefijo == prefijo && f.Anio == anio, cancellationToken);
        if (consecutivo is null)
        {
            consecutivo = new FolioConsecutivo { Prefijo = prefijo, Anio = anio, Ultimo = 0 };
            db.FoliosConsecutivos.Add(consecutivo);
        }
        consecutivo.Ultimo++;
        return $"{prefijo}-{anio}-{consecutivo.Ultimo:D6}";
    }
}

public sealed class RelojMexico : IReloj
{
    public DateTime Ahora => ZonaMexico.Ahora();
}

using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.Comun;

/// <summary>Búsquedas que repiten varios casos de uso.</summary>
public static class Busquedas
{
    public static async Task<Hospitalizacion> HospitalizacionActivaAsync(this IPisoDbContext db, string folioHospitalizacion, CancellationToken ct)
    {
        var hospitalizacion = await db.Hospitalizaciones.Include(h => h.ReservaCama).Include(h => h.Cama).ThenInclude(c => c!.Habitacion)
            .FirstOrDefaultAsync(h => h.FolioHospitalizacion == folioHospitalizacion, ct)
            ?? throw new NoEncontradoException("HOSPITALIZACION_NO_ENCONTRADA", "No existe una hospitalización con ese folio.");
        if (hospitalizacion.Estado != EstadosHospitalizacion.Hospitalizado)
            throw new ConflictoException("PACIENTE_EGRESADO", "El paciente ya fue egresado del piso.");
        return hospitalizacion;
    }

    public static async Task<Hospitalizacion> HospitalizacionAsync(this IPisoDbContext db, string folioHospitalizacion, CancellationToken ct)
        => await db.Hospitalizaciones.Include(h => h.ReservaCama).Include(h => h.Cama).ThenInclude(c => c!.Habitacion)
               .FirstOrDefaultAsync(h => h.FolioHospitalizacion == folioHospitalizacion, ct)
           ?? throw new NoEncontradoException("HOSPITALIZACION_NO_ENCONTRADA", "No existe una hospitalización con ese folio.");

    /// <summary>Busca una cama por su número, por ejemplo "205-B".</summary>
    public static async Task<Cama> CamaPorNumeroAsync(this IPisoDbContext db, string numero, CancellationToken ct)
        => await db.Camas.Include(c => c.Habitacion).FirstOrDefaultAsync(c => c.Numero == numero && c.Activa, ct)
           ?? throw new NoEncontradoException("CAMA_NO_ENCONTRADA", $"No existe la cama {numero}.");

    public static void Validar(bool condicion, string codigo, string detalle)
    {
        if (!condicion) throw new DatosInvalidosException(codigo, detalle);
    }

    public static void ValidarCatalogo(string? valor, string[] permitidos, string campo)
    {
        if (valor is null || !permitidos.Contains(valor))
            throw new DatosInvalidosException("VALOR_NO_VALIDO",
                $"El campo {campo} debe ser uno de: {string.Join(", ", permitidos)}.");
    }
}

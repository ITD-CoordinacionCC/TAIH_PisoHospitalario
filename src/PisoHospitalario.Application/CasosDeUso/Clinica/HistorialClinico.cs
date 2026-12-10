using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Clinica;

/// <summary>CU 10: registrar una nota del historial clínico de piso, con sus diagnósticos CIE-10.</summary>
public sealed record RegistrarNotaHistorialCommand(string FolioHospitalizacion, string Evolucion, IReadOnlyList<DiagnosticoDto>? Diagnosticos) : IRequest<NotaHistorialDto>;

public sealed class RegistrarNotaHistorialHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<RegistrarNotaHistorialCommand, NotaHistorialDto>
{
    private static readonly string[] Tipos = { "PRINCIPAL", "SECUNDARIO" };
    private static readonly string[] Certezas = { "PRESUNTIVO", "DEFINITIVO" };

    public async Task<NotaHistorialDto> Handle(RegistrarNotaHistorialCommand request, CancellationToken ct)
    {
        Busquedas.Validar(!string.IsNullOrWhiteSpace(request.Evolucion), "EVOLUCION_REQUERIDA", "Escribe la evolución del paciente.");
        var diagnosticos = request.Diagnosticos ?? Array.Empty<DiagnosticoDto>();
        foreach (var d in diagnosticos)
        {
            Busquedas.Validar(!string.IsNullOrWhiteSpace(d.CodigoCie10), "CIE10_REQUERIDO", "Cada diagnóstico necesita su código CIE-10.");
            Busquedas.ValidarCatalogo(d.Tipo, Tipos, "tipo");
            Busquedas.ValidarCatalogo(d.Certeza, Certezas, "certeza");
        }
        var h = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var nota = new NotaHistorial
        {
            HospitalizacionId = h.Id, MedicoUuid = usuario.PersonalUuid, Fecha = reloj.Ahora, Evolucion = request.Evolucion,
            Diagnosticos = diagnosticos.Select(d => new Diagnostico
            {
                CodigoCie10 = d.CodigoCie10.Trim().ToUpperInvariant(), Descripcion = d.Descripcion, Tipo = d.Tipo, Certeza = d.Certeza
            }).ToList()
        };
        db.NotasHistorial.Add(nota);
        await db.SaveChangesAsync(ct);
        return Mapear(nota);
    }

    internal static NotaHistorialDto Mapear(NotaHistorial n) => new(n.Id, n.Fecha, n.MedicoUuid, n.Evolucion,
        n.Diagnosticos.Select(d => new DiagnosticoDto(d.CodigoCie10, d.Descripcion, d.Tipo, d.Certeza)).ToList());
}

/// <summary>CU 10: consultar el historial clínico de piso de una hospitalización.</summary>
public sealed record ConsultarHistorialQuery(string FolioHospitalizacion) : IRequest<IReadOnlyList<NotaHistorialDto>>;

public sealed class ConsultarHistorialHandler(IPisoLectura db) : IRequestHandler<ConsultarHistorialQuery, IReadOnlyList<NotaHistorialDto>>
{
    public async Task<IReadOnlyList<NotaHistorialDto>> Handle(ConsultarHistorialQuery request, CancellationToken ct)
    {
        var h = await db.HospitalizacionAsync(request.FolioHospitalizacion, ct);
        var notas = await db.NotasHistorial.AsNoTracking().Include(n => n.Diagnosticos)
            .Where(n => n.HospitalizacionId == h.Id).OrderByDescending(n => n.Fecha).ToListAsync(ct);
        return notas.Select(RegistrarNotaHistorialHandler.Mapear).ToList();
    }
}

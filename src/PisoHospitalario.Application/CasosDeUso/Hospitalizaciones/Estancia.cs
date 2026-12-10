using MediatR;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.CasosDeUso.Hospitalizaciones;

/// <summary>CU 6: trasladar al paciente a otra cama.</summary>
public sealed record TrasladarPacienteCommand(string FolioHospitalizacion, string CamaDestino, string? Motivo) : IRequest<HospitalizacionDto>;

public sealed class TrasladarPacienteHandler(IPisoEscritura db, IReloj reloj, IUsuarioActual usuario)
    : IRequestHandler<TrasladarPacienteCommand, HospitalizacionDto>
{
    public async Task<HospitalizacionDto> Handle(TrasladarPacienteCommand request, CancellationToken ct)
    {
        var hospitalizacion = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);
        var origen = hospitalizacion.Cama!;
        var destino = await db.CamaPorNumeroAsync(request.CamaDestino, ct);
        if (destino.Id == origen.Id)
            throw new DatosInvalidosException("MISMA_CAMA", "El paciente ya está en esa cama.");
        if (destino.Estado != EstadosCama.Libre)
            throw new ConflictoException("CAMA_NO_DISPONIBLE", $"La cama {destino.Numero} no está libre.");

        origen.Estado = EstadosCama.EnLimpieza;
        destino.Estado = EstadosCama.Ocupada;
        hospitalizacion.CamaId = destino.Id;
        hospitalizacion.Cama = destino;
        db.TrasladosCama.Add(new TrasladoCama
        {
            HospitalizacionId = hospitalizacion.Id, CamaOrigenId = origen.Id, CamaDestinoId = destino.Id,
            Fecha = reloj.Ahora, Motivo = request.Motivo, PersonalUuid = usuario.PersonalUuid
        });
        await db.SaveChangesAsync(ct);
        return HospitalizacionDto.Desde(hospitalizacion);
    }
}

/// <summary>CU 9: asignar un paciente a una enfermera en un turno.</summary>
public sealed record AsignarEnfermeraCommand(string FolioHospitalizacion, Guid EnfermeraUuid, string Turno, DateOnly Fecha) : IRequest<Unit>;

public sealed class AsignarEnfermeraHandler(IPisoEscritura db) : IRequestHandler<AsignarEnfermeraCommand, Unit>
{
    public async Task<Unit> Handle(AsignarEnfermeraCommand request, CancellationToken ct)
    {
        Busquedas.ValidarCatalogo(request.Turno, Domain.Constantes.Turnos.Todos, "turno");
        Busquedas.Validar(request.EnfermeraUuid != Guid.Empty, "ENFERMERA_REQUERIDA", "enfermeraUuid es obligatorio.");
        var hospitalizacion = await db.HospitalizacionActivaAsync(request.FolioHospitalizacion, ct);

        var anterior = await db.AsignacionesEnfermeria.FirstOrDefaultAsync(a =>
            a.HospitalizacionId == hospitalizacion.Id && a.Turno == request.Turno && a.Fecha == request.Fecha, ct);
        if (anterior is not null) db.AsignacionesEnfermeria.Remove(anterior);

        db.AsignacionesEnfermeria.Add(new AsignacionEnfermeria
        {
            HospitalizacionId = hospitalizacion.Id, EnfermeraUuid = request.EnfermeraUuid, Turno = request.Turno, Fecha = request.Fecha
        });
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

/// <summary>CU 9: lista de enfermeras, que da Trabajo Social (TS-1).</summary>
public sealed record ConsultarEnfermerasQuery : IRequest<ListaExternaDto<PersonalDto>>;

public sealed class ConsultarEnfermerasHandler(IClienteModulos cliente) : IRequestHandler<ConsultarEnfermerasQuery, ListaExternaDto<PersonalDto>>
{
    public async Task<ListaExternaDto<PersonalDto>> Handle(ConsultarEnfermerasQuery request, CancellationToken ct)
    {
        var resultado = await cliente.ConsultarAsync(Modulos.TrabajoSocial, "/api/personal?rol=ENFERMERIA", ct);
        if (!resultado.Exito || resultado.Cuerpo is not { } cuerpo) return new(false, Array.Empty<PersonalDto>());

        // TS regresa la lista como data: [ { type, attributes } ].
        var lista = new List<PersonalDto>();
        if (cuerpo.TryGetProperty("data", out var data) && data.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var elemento in data.EnumerateArray())
            {
                var a = elemento.TryGetProperty("attributes", out var atributos) ? atributos : elemento;
                if (a.TryGetProperty("personalUuid", out var uuid) && uuid.TryGetGuid(out var id))
                    lista.Add(new PersonalDto(id,
                        a.TryGetProperty("nombre", out var n) ? n.GetString() ?? string.Empty : string.Empty,
                        a.TryGetProperty("rol", out var r) ? r.GetString() ?? string.Empty : string.Empty));
            }
        }
        return new(true, lista);
    }
}

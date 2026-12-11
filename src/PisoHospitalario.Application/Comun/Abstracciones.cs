using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Application.Comun;

/// <summary>Tablas del módulo. Las dos bases (escritura y lectura) tienen el mismo modelo.</summary>
public interface IPisoDbContext
{
    DbSet<Habitacion> Habitaciones { get; }
    DbSet<Cama> Camas { get; }
    DbSet<ReservaCama> ReservasCama { get; }
    DbSet<Hospitalizacion> Hospitalizaciones { get; }
    DbSet<IngresoPostoperatorio> IngresosPostoperatorios { get; }
    DbSet<TrasladoCama> TrasladosCama { get; }
    DbSet<AsignacionEnfermeria> AsignacionesEnfermeria { get; }
    DbSet<NotaHistorial> NotasHistorial { get; }
    DbSet<Diagnostico> Diagnosticos { get; }
    DbSet<IndicacionMedica> IndicacionesMedicas { get; }
    DbSet<SignoVital> SignosVitales { get; }
    DbSet<EntregaTurno> EntregasTurno { get; }
    DbSet<Prescripcion> Prescripciones { get; }
    DbSet<AdministracionMedicamento> AdministracionesMedicamento { get; }
    DbSet<ValoracionPostoperatoria> ValoracionesPostoperatorias { get; }
    DbSet<Dieta> Dietas { get; }
    DbSet<ConsumoAlimento> ConsumosAlimento { get; }
    DbSet<RegistroCuidado> RegistrosCuidado { get; }
    DbSet<EvaluacionRiesgo> EvaluacionesRiesgo { get; }
    DbSet<Procedimiento> Procedimientos { get; }
    DbSet<EventoAgenda> EventosAgenda { get; }
    DbSet<HorarioMedico> HorariosMedico { get; }
    DbSet<Transfusion> Transfusiones { get; }
    DbSet<SolicitudExterna> SolicitudesExternas { get; }
    DbSet<FolioConsecutivo> FoliosConsecutivos { get; }
}

/// <summary>Base principal: la usan los comandos (CQRS).</summary>
public interface IPisoEscritura : IPisoDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Réplica de lectura: la usan las consultas (CQRS). No guarda cambios.</summary>
public interface IPisoLectura : IPisoDbContext
{
}

/// <summary>Hora local del centro de México, sin zona.</summary>
public interface IReloj
{
    DateTime Ahora { get; }
}

/// <summary>Genera folios como PH-RC-2026-000001.</summary>
public interface IGeneradorFolios
{
    Task<string> SiguienteAsync(string prefijo, CancellationToken cancellationToken);
}

/// <summary>Datos de quien hace la petición, tomados del token.</summary>
public interface IUsuarioActual
{
    Guid? PersonalUuid { get; }
    string? Modulo { get; }
}

/// <summary>Datos de Piso que asignan otros módulos y se ponen en appsettings.</summary>
public interface IConfiguracionPiso
{
    /// <summary>Área que Almacén dio de alta para Piso (Modulos:Almacen:AreaSolicitanteId).</summary>
    string? AreaSolicitanteAlmacen { get; }
}

/// <summary>
/// Llamadas a otros módulos. Tiene una versión simulada y una HTTP, que se eligen
/// por módulo en la configuración.
/// </summary>
public interface IClienteModulos
{
    Task<ResultadoExterno> EnviarAsync(string modulo, string ruta, object cuerpo, CancellationToken cancellationToken);
    Task<ResultadoExterno> ConsultarAsync(string modulo, string ruta, CancellationToken cancellationToken);
}

/// <summary>Resultado de una llamada a otro módulo.</summary>
public sealed class ResultadoExterno
{
    /// <summary>false si no hubo conexión, pasaron 5 segundos, o regresó 5xx o 429.</summary>
    public bool Disponible { get; init; }
    public int Status { get; init; }
    public JsonElement? Cuerpo { get; init; }
    public string? Error { get; init; }

    public bool Exito => Disponible && Status is >= 200 and < 300;

    public static ResultadoExterno NoDisponible(string error) => new() { Disponible = false, Error = error };

    /// <summary>Lee una respuesta guardada (UltimaRespuestaJson) para buscar campos en ella.</summary>
    public static ResultadoExterno DesdeJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new() { Disponible = true };
        try
        {
            return new() { Disponible = true, Cuerpo = JsonDocument.Parse(json).RootElement.Clone() };
        }
        catch (JsonException)
        {
            return new() { Disponible = true };
        }
    }

    /// <summary>
    /// Busca un campo de texto en la respuesta. Revisa data.attributes, data y la raíz,
    /// para leer tanto el formato estándar como el JSON plano de Banco de Sangre.
    /// </summary>
    public string? LeerTexto(params string[] nombres)
    {
        foreach (var nodo in NodosCandidatos())
        {
            foreach (var nombre in nombres)
            {
                if (nodo.ValueKind == JsonValueKind.Object && nodo.TryGetProperty(nombre, out var valor))
                {
                    return valor.ValueKind switch
                    {
                        JsonValueKind.String => valor.GetString(),
                        JsonValueKind.Null => null,
                        _ => valor.GetRawText()
                    };
                }
            }
        }
        return null;
    }

    private IEnumerable<JsonElement> NodosCandidatos()
    {
        if (Cuerpo is not { } raiz) yield break;
        if (raiz.ValueKind == JsonValueKind.Object && raiz.TryGetProperty("data", out var data))
        {
            if (data.ValueKind == JsonValueKind.Object)
            {
                if (data.TryGetProperty("attributes", out var atributos)) yield return atributos;
                yield return data;
            }
            else if (data.ValueKind == JsonValueKind.Array && data.GetArrayLength() > 0)
            {
                var primero = data[0];
                if (primero.TryGetProperty("attributes", out var atributos)) yield return atributos;
            }
        }
        yield return raiz;
    }
}

/// <summary>Resultado de un pedido que puede llegar repetido: Creado=false si ya existía (responde 200).</summary>
public sealed record Resultado<T>(T Datos, bool Creado);

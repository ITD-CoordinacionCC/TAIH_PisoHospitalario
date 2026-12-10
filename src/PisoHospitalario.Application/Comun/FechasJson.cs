using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PisoHospitalario.Application.Comun;

/// <summary>
/// Fechas en ISO 8601, hora local del centro de México, sin zona: 2026-12-10T09:00:00 (sección 6).
/// Al leer acepta también fechas con Z o con zona (por ejemplo las de Banco de Sangre) y las pasa a hora local.
/// </summary>
public sealed class FechaLocalConverter : JsonConverter<DateTime>
{
    public const string Formato = "yyyy-MM-dd'T'HH:mm:ss";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var texto = reader.GetString() ?? throw new JsonException("Fecha vacía.");
        var fecha = DateTimeOffset.Parse(texto, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal | DateTimeStyles.AllowWhiteSpaces);
        var sinZona = texto.EndsWith('Z') || texto.Contains('+') || texto.LastIndexOf('-') > 9
            ? TimeZoneInfo.ConvertTime(fecha, ZonaMexico.Zona).DateTime
            : fecha.DateTime;
        return DateTime.SpecifyKind(sinZona, DateTimeKind.Unspecified);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Formato, CultureInfo.InvariantCulture));
}

/// <summary>Fechas sin hora: 2026-12-10.</summary>
public sealed class FechaSoloConverter : JsonConverter<DateOnly>
{
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateOnly.ParseExact(reader.GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
}

public static class ZonaMexico
{
    public static readonly TimeZoneInfo Zona = Buscar();

    private static TimeZoneInfo Buscar()
    {
        foreach (var id in new[] { "America/Mexico_City", "Central Standard Time (Mexico)" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.CreateCustomTimeZone("CST-MX", TimeSpan.FromHours(-6), "Centro de México", "Centro de México");
    }

    public static DateTime Ahora() =>
        DateTime.SpecifyKind(TimeZoneInfo.ConvertTime(DateTime.UtcNow, Zona), DateTimeKind.Unspecified);
}

public static class OpcionesJson
{
    /// <summary>Opciones del contrato: camelCase, fechas locales sin zona y null en campos sin valor.</summary>
    public static JsonSerializerOptions Contrato { get; } = Crear();

    public static void Configurar(JsonSerializerOptions opciones)
    {
        opciones.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        opciones.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        opciones.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        opciones.Converters.Add(new FechaLocalConverter());
        opciones.Converters.Add(new FechaSoloConverter());
    }

    private static JsonSerializerOptions Crear()
    {
        var opciones = new JsonSerializerOptions();
        Configurar(opciones);
        return opciones;
    }
}

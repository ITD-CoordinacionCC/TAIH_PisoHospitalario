using Microsoft.AspNetCore.Mvc;
using PisoHospitalario.API.Contrato;
using PisoHospitalario.API.Seguridad;
using PisoHospitalario.Application;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Infrastructure;
using PisoHospitalario.Infrastructure.Persistencia;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAplicacion();
builder.Services.AddInfraestructura(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualHttp>();
builder.Services.AddAutenticacionPiso(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddExceptionHandler<ManejadorErrores>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddJsonOptions(o => OpcionesJson.Configurar(o.JsonSerializerOptions))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Datos que no se pueden leer (por ejemplo, un UUID mal escrito): 400 con el formato de errores del contrato.
        o.InvalidModelStateResponseFactory = contexto =>
        {
            var campos = contexto.ModelState
                .Where(e => e.Value?.Errors.Count > 0 && e.Key.StartsWith('$'))
                .Select(e => e.Key.Replace("$.data.attributes.", string.Empty).Replace("$.", string.Empty))
                .Distinct().ToList();
            var detalle = campos.Count > 0
                ? $"Revisa el valor de: {string.Join(", ", campos)}."
                : "La petición no tiene el formato esperado: { \"data\": { \"type\", \"attributes\" } }.";
            return new BadRequestObjectResult(Respuesta.Error("DATOS_INVALIDOS", "Bad Request", detalle, 400));
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new() { Title = "Piso Hospitalario (PH)", Version = "v1" }));

var app = builder.Build();

if (app.Configuration.GetValue("BaseDatos:CrearAlIniciar", false))
{
    using var alcance = app.Services.CreateScope();
    var db = alcance.ServiceProvider.GetRequiredService<PisoEscrituraContext>();
    await InicializadorBaseDatos.InicializarAsync(db, app.Configuration.GetValue("BaseDatos:SembrarDatos", false));
}

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
// Sin redirección a https (sección 5 del contrato).
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

/// <summary>Visible para las pruebas de integración.</summary>
public partial class Program;

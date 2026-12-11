using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;
using PisoHospitalario.Domain.Entidades;
using PisoHospitalario.Infrastructure.Integracion;
using PisoHospitalario.Infrastructure.Persistencia;

namespace PisoHospitalario.Tests;

/// <summary>
/// Base de datos en memoria (EF Core InMemory) con el mismo modelo que SQL Server, como pidió el profesor:
/// GitHub Actions no tiene la base real. Las dos "bases" (escritura y lectura) comparten la misma memoria.
/// </summary>
public sealed class Escenario
{
    public PisoEscrituraContext Escritura { get; }
    public PisoLecturaContext Lectura { get; }
    public RelojFijo Reloj { get; } = new(new DateTime(2026, 12, 10, 9, 0, 0));
    public UsuarioPrueba Usuario { get; } = new();
    public IClienteModulos Cliente { get; set; } = new ClienteModulosSimulado();
    public GeneradorFolios Folios { get; }

    public static readonly Guid Paciente = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6");

    public Escenario()
    {
        var nombre = Guid.NewGuid().ToString();
        var raiz = new InMemoryDatabaseRoot();
        Escritura = new PisoEscrituraContext(new DbContextOptionsBuilder<PisoEscrituraContext>().UseInMemoryDatabase(nombre, raiz).Options);
        Lectura = new PisoLecturaContext(new DbContextOptionsBuilder<PisoLecturaContext>().UseInMemoryDatabase(nombre, raiz).Options);
        Folios = new GeneradorFolios(Escritura, Reloj);
        Sembrar();
    }

    public ServicioSolicitudesExternas Solicitudes => new(Escritura, Cliente, Folios, Reloj);

    /// <summary>Semilla: habitación 201 con dos camas libres y habitación 202 con una.</summary>
    private void Sembrar()
    {
        Escritura.Habitaciones.AddRange(
            new Habitacion { Numero = "201", Camas = { new Cama { Numero = "201-A" }, new Cama { Numero = "201-B" } } },
            new Habitacion { Numero = "202", Camas = { new Cama { Numero = "202-A" } } });
        Escritura.SaveChanges();
    }

    public Task<int> GuardarAsync() => Escritura.SaveChangesAsync();
}

public sealed class RelojFijo(DateTime ahora) : IReloj
{
    public DateTime Ahora { get; set; } = ahora;
}

public sealed class UsuarioPrueba : IUsuarioActual
{
    public Guid? PersonalUuid { get; set; } = Guid.Parse("11223344-5566-7788-99aa-bbccddeeff00");
    public string? Modulo => Modulos.PisoHospitalario;
}

/// <summary>Simula un módulo caído.</summary>
public sealed class ClienteCaido : IClienteModulos
{
    public Task<ResultadoExterno> EnviarAsync(string modulo, string ruta, object cuerpo, CancellationToken ct) =>
        Task.FromResult(ResultadoExterno.NoDisponible($"{modulo} no respondió."));

    public Task<ResultadoExterno> ConsultarAsync(string modulo, string ruta, CancellationToken ct) =>
        Task.FromResult(ResultadoExterno.NoDisponible($"{modulo} no respondió."));
}

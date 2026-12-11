using System.Text.Json;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Constantes;

namespace PisoHospitalario.Infrastructure.Integracion;

/// <summary>
/// Versión simulada de cada módulo: regresa los JSON de ejemplo acordados, para que Piso funcione
/// aunque el otro módulo no esté listo (nadie espera a nadie).
/// </summary>
public sealed class ClienteModulosSimulado : IClienteModulos
{
    private int consecutivo;

    public Task<ResultadoExterno> EnviarAsync(string modulo, string ruta, object cuerpo, CancellationToken ct)
    {
        var numero = Interlocked.Increment(ref consecutivo).ToString("D6");
        var anio = DateTime.Now.Year;
        object respuesta = modulo switch
        {
            // Recepciones, destinos y reportes de BS responden solo con idRegistro.
            Modulos.BancoSangre when ruta.Contains("/destinos") || ruta.Contains("/recepciones") || ruta.Contains("reportes-eventos")
                => new { idRegistro = Guid.NewGuid() },
            Modulos.BancoSangre => new { folio = $"SOL-SIM-{anio}-{numero}", estado = "recibida" },
            Modulos.Farmacia when ruta.StartsWith("/api/despachos-hospitalarios") => Sobre("despachoHospitalario", new { folioDespacho = $"FAR-DH-{anio}-{numero}", estado = "RECIBIDO" }),
            Modulos.Farmacia => Sobre("receta", new { folioReceta = $"FAR-RX-{anio}-{numero}", estado = "RECIBIDA" }),
            Modulos.Quirofano => Sobre("solicitudCirugia", new { folioSolicitud = $"QX-SOL-{anio}-{numero}", estado = "SOLICITADA", avisos = Array.Empty<string>() }),
            Modulos.Almacen when ruta.Contains("mantenimiento") => new { folio = $"MANT-SIM-{anio}-{numero}", estado = "ABIERTO", equipoDisponible = (bool?)null, resolucion = (string?)null },
            Modulos.Almacen => new { folio = $"ALM-SI-{anio}-{numero}", estado = "RECIBIDA" },
            Modulos.Imagenologia => Sobre("solicitudEstudio", new { folioSolicitud = $"IMG-{anio}-{numero}", estado = "SOLICITADA" }),
            Modulos.TrabajoSocial => Sobre("solicitudIntervencion", new { folioSolicitud = $"TS-SI-{anio}-{numero}", estado = "PENDIENTE" }),
            Modulos.ConsultaExterna => Sobre("solicitudCita", new { folioSolicitud = $"CE-SC-{anio}-{numero}", estado = "SOLICITADA" }),
            Modulos.Expediente => Sobre("documentoClinico", new { folioDocumento = $"EXP-DOC-{anio}-{numero}", estado = "REGISTRADO" }),
            _ => Sobre("respuesta", new { folio = $"{modulo}-SIM-{numero}", estado = "RECIBIDA" })
        };
        return Task.FromResult(Ok(respuesta, 201));
    }

    public Task<ResultadoExterno> ConsultarAsync(string modulo, string ruta, CancellationToken ct)
    {
        object respuesta = modulo switch
        {
            Modulos.Expediente when ruta.StartsWith("/api/pacientes/") => Sobre("paciente", new
            {
                pacienteUuid = ruta["/api/pacientes/".Length..], nombre = "Paciente", apellidoPaterno = "De", apellidoMaterno = "Prueba",
                fechaNacimiento = "1980-05-20", sexo = "F", curp = (string?)null
            }),
            Modulos.TrabajoSocial when ruta.StartsWith("/api/personal") => new
            {
                data = new[]
                {
                    new { type = "personal", attributes = new { personalUuid = "11223344-5566-7788-99aa-bbccddeeff00", nombre = "Ana Ruiz Soto", rol = "Enfermería" } },
                    new { type = "personal", attributes = new { personalUuid = "22334455-6677-8899-aabb-ccddeeff0011", nombre = "Luis Mora Díaz", rol = "Enfermería" } }
                }
            },
            Modulos.TrabajoSocial => Sobre("solicitudIntervencion", new { estado = "ATENDIDA", observaciones = "Simulado" }),
            Modulos.Farmacia when ruta.StartsWith("/api/medicamentos") => Sobre("medicamentos", new[]
            {
                new { claveMedicamento = "MED-0104", nombreGenerico = "Paracetamol", presentacion = "Solución inyectable 1 g/100 mL" },
                new { claveMedicamento = "MED-0242", nombreGenerico = "Ceftriaxona", presentacion = "Polvo para solución inyectable 1 g" }
            }),
            Modulos.Farmacia when ruta.StartsWith("/api/existencias") => Sobre("existencia", new { disponible = true, cantidadDisponible = 240 }),
            Modulos.Farmacia => Sobre("receta", new { estado = "LISTA_PARA_RECOGER", alternativas = Array.Empty<string>() }),
            Modulos.Quirofano when ruta.Contains("procedimientos") => Sobre("procedimientos", new[]
            {
                new { claveProcedimiento = "PRC-001", nombre = "Apendicectomía", especialidad = "CIRUGIA_GENERAL", duracionMinutos = 60 },
                new { claveProcedimiento = "PRC-002", nombre = "Colecistectomía laparoscópica", especialidad = "CIRUGIA_GENERAL", duracionMinutos = 90 }
            }),
            Modulos.Quirofano => Sobre("solicitudCirugia", new { estado = "PROGRAMADA", motivoRechazo = (string?)null }),
            Modulos.Almacen when ruta.StartsWith("/api/catalogo") => Sobre("insumos", new[]
            {
                new { clave = "ALM-ROP-001", nombre = "Sábana clínica", unidad = "PIEZA" },
                new { clave = "ALM-EQ-010", nombre = "Bomba de infusión", unidad = "EQUIPO" }
            }),
            Modulos.Almacen when ruta.Contains("mantenimiento") => new { folio = ruta.Split('/').Last(), estado = "CERRADO", equipoDisponible = true, resolucion = "Simulado: el equipo quedó disponible." },
            Modulos.Almacen => Sobre("seguimiento", new { estado = "SURTIDA" }),
            Modulos.Imagenologia when ruta.StartsWith("/api/catalogo/estudios") => new
            {
                data = new[]
                {
                    new { type = "estudioCatalogo", id = "1", attributes = new { codigo = "RADIOGRAFIA", nombre = "Radiografía", modalidad = "RX" } },
                    new { type = "estudioCatalogo", id = "2", attributes = new { codigo = "RADIOGRAFIA_PORTATIL", nombre = "Radiografía portátil", modalidad = "RX" } },
                    new { type = "estudioCatalogo", id = "4", attributes = new { codigo = "ULTRASONIDO", nombre = "Ultrasonido", modalidad = "US" } },
                    new { type = "estudioCatalogo", id = "5", attributes = new { codigo = "TOMOGRAFIA", nombre = "Tomografía", modalidad = "CT" } }
                }
            },
            Modulos.Imagenologia => Sobre("solicitudEstudio", new
            {
                folioSolicitud = ruta.Split('/').Last(), estado = "INFORMADA", motivoCancelacion = (string?)null,
                realizacion = new { accessionNumber = "ACC-SIM-000001", pacsStudyId = "pacs-sim-0001" },
                informe = new { hallazgos = "Simulado: no se observan lesiones agudas.", impresion = "Estudio sin alteraciones agudas.", firmado = true }
            }),
            Modulos.BancoSangre when ruta.StartsWith("/api/v1/disponibilidad") => new { componente = "ERITROCITOS", disponibles = 8, consultadoEn = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") },
            Modulos.BancoSangre when ruta.StartsWith("/api/v1/entregas/") => new
            {
                folioEntrega = ruta.Split('/')[4], folioSolicitud = "SOL-SIM-2026-000001",
                unidades = new[] { "6a0c7e2e-0000-4000-8000-000000000001", "6a0c7e2e-0000-4000-8000-000000000002" }
            },
            Modulos.BancoSangre => new
            {
                folio = ruta.Split('/').Last(), estado = "en_atencion", solicitadas = 2, reservadas = 0, entregadas = 2, pendientesDeEntrega = 0, canceladas = 0,
                entregas = new[]
                {
                    new
                    {
                        folioEntrega = "ENT-SIM-2026-000001", folioSolicitud = ruta.Split('/').Last(),
                        unidades = new[] { "6a0c7e2e-0000-4000-8000-000000000001", "6a0c7e2e-0000-4000-8000-000000000002" }
                    }
                }
            },
            Modulos.ConsultaExterna => Sobre("solicitudCita", new { estado = "PROGRAMADA", fechaCita = "2026-12-21T10:30:00" }),
            _ => Sobre("respuesta", new { estado = "RECIBIDA" })
        };
        return Task.FromResult(Ok(respuesta, 200));
    }

    private static object Sobre(string tipo, object atributos) => new { data = new { type = tipo, attributes = atributos } };

    private static ResultadoExterno Ok(object cuerpo, int status) => new()
    {
        Disponible = true, Status = status, Cuerpo = JsonSerializer.SerializeToElement(cuerpo, OpcionesJson.Estandar)
    };
}

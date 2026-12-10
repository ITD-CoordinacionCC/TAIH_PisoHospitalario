using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PisoHospitalario.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntregasTurno",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Turno = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    EntregaUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaEntrega = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecibeUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaRecepcion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ObservacionesRecepcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntregasTurno", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FoliosConsecutivos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Prefijo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Ultimo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoliosConsecutivos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Habitaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Camas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HabitacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Camas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Camas_Habitaciones_HabitacionId",
                        column: x => x.HabitacionId,
                        principalTable: "Habitaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReservasCama",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioReserva = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ModuloOrigen = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ClaveOrigen = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FolioReferencia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PacienteUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Servicio = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaIngresoEstimada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MedicoSolicitanteUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DiagnosticoIngreso = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Motivo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Prioridad = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CamaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotivoRechazo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservasCama", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservasCama_Camas_CamaId",
                        column: x => x.CamaId,
                        principalTable: "Camas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Hospitalizaciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioHospitalizacion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReservaCamaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PacienteUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CamaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Servicio = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEgreso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TipoAlta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ResumenAlta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndicacionesCasa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hospitalizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hospitalizaciones_Camas_CamaId",
                        column: x => x.CamaId,
                        principalTable: "Camas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hospitalizaciones_ReservasCama_ReservaCamaId",
                        column: x => x.ReservaCamaId,
                        principalTable: "ReservasCama",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AsignacionesEnfermeria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Turno = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionesEnfermeria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionesEnfermeria_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsumosAlimento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comida = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PorcentajeConsumido = table.Column<int>(type: "int", nullable: false),
                    Tolerancia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumosAlimento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumosAlimento_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Dietas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicoUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TipoDieta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Indicaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dietas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dietas_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionesRiesgo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Puntaje = table.Column<int>(type: "int", nullable: false),
                    Nivel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionesRiesgo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluacionesRiesgo_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventosAgenda",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponsableUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosAgenda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventosAgenda_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IndicacionesMedicas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicoUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModificadoPorUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Justificacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicacionesMedicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IndicacionesMedicas_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IngresosPostoperatorios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioIngreso = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ModuloOrigen = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ClaveOrigen = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FolioReferencia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReservaCamaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PacienteUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProcedimientoRealizado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TipoAnestesia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HoraSalidaSala = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndicacionesPostoperatorias = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntregadoPorUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresosPostoperatorios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IngresosPostoperatorios_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IngresosPostoperatorios_ReservasCama_ReservaCamaId",
                        column: x => x.ReservaCamaId,
                        principalTable: "ReservasCama",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NotasHistorial",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicoUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Evolucion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotasHistorial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotasHistorial_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prescripciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicoUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClaveMedicamento = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NombreMedicamento = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Dosis = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ViaAdministracion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FrecuenciaHoras = table.Column<int>(type: "int", nullable: false),
                    DuracionDias = table.Column<int>(type: "int", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescripciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prescripciones_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Procedimientos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IndicadoPorUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaIndicado = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RealizadoPorUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaRealizado = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procedimientos_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosCuidado",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosCuidado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosCuidado_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SignosVitales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaToma = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PresionSistolica = table.Column<int>(type: "int", nullable: false),
                    PresionDiastolica = table.Column<int>(type: "int", nullable: false),
                    FrecuenciaCardiaca = table.Column<int>(type: "int", nullable: false),
                    FrecuenciaRespiratoria = table.Column<int>(type: "int", nullable: false),
                    TemperaturaC = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    SaturacionO2 = table.Column<int>(type: "int", nullable: false),
                    PesoKg = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    TallaCm = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    FueraDeRango = table.Column<bool>(type: "bit", nullable: false),
                    Alertas = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignosVitales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignosVitales_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolicitudesExternas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioReferencia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ClaveOrigen = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Modulo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PacienteUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CamaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RutaEnvio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RutaConsulta = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CuerpoJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FolioExterno = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    EstadoExterno = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    EstadoEnvio = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UltimoError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UltimaRespuestaJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Intentos = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitudesExternas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitudesExternas_Camas_CamaId",
                        column: x => x.CamaId,
                        principalTable: "Camas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SolicitudesExternas_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TrasladosCama",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CamaOrigenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CamaDestinoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PersonalUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrasladosCama", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrasladosCama_Camas_CamaDestinoId",
                        column: x => x.CamaDestinoId,
                        principalTable: "Camas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrasladosCama_Camas_CamaOrigenId",
                        column: x => x.CamaOrigenId,
                        principalTable: "Camas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrasladosCama_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ValoracionesPostoperatorias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonalUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EscalaDolor = table.Column<int>(type: "int", nullable: false),
                    EstadoHerida = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NivelConciencia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    HayComplicacion = table.Column<bool>(type: "bit", nullable: false),
                    DescripcionComplicacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValoracionesPostoperatorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ValoracionesPostoperatorias_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Diagnosticos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotaHistorialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoCie10 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Certeza = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diagnosticos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Diagnosticos_NotasHistorial_NotaHistorialId",
                        column: x => x.NotaHistorialId,
                        principalTable: "NotasHistorial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdministracionesMedicamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrescripcionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aplicado = table.Column<bool>(type: "bit", nullable: false),
                    MotivoNoAplicado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministracionesMedicamento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdministracionesMedicamento_Prescripciones_PrescripcionId",
                        column: x => x.PrescripcionId,
                        principalTable: "Prescripciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transfusiones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HospitalizacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitudSangreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioEntrega = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnidadUid = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnfermeraUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReporteDestinoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transfusiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transfusiones_Hospitalizaciones_HospitalizacionId",
                        column: x => x.HospitalizacionId,
                        principalTable: "Hospitalizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transfusiones_SolicitudesExternas_SolicitudSangreId",
                        column: x => x.SolicitudSangreId,
                        principalTable: "SolicitudesExternas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdministracionesMedicamento_PrescripcionId",
                table: "AdministracionesMedicamento",
                column: "PrescripcionId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesEnfermeria_HospitalizacionId",
                table: "AsignacionesEnfermeria",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Camas_HabitacionId",
                table: "Camas",
                column: "HabitacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Camas_Numero",
                table: "Camas",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsumosAlimento_HospitalizacionId",
                table: "ConsumosAlimento",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnosticos_NotaHistorialId",
                table: "Diagnosticos",
                column: "NotaHistorialId");

            migrationBuilder.CreateIndex(
                name: "IX_Dietas_HospitalizacionId",
                table: "Dietas",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionesRiesgo_HospitalizacionId",
                table: "EvaluacionesRiesgo",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EventosAgenda_HospitalizacionId",
                table: "EventosAgenda",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_FoliosConsecutivos_Prefijo_Anio",
                table: "FoliosConsecutivos",
                columns: new[] { "Prefijo", "Anio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_Numero",
                table: "Habitaciones",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hospitalizaciones_CamaId",
                table: "Hospitalizaciones",
                column: "CamaId");

            migrationBuilder.CreateIndex(
                name: "IX_Hospitalizaciones_FolioHospitalizacion",
                table: "Hospitalizaciones",
                column: "FolioHospitalizacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hospitalizaciones_PacienteUuid_Estado",
                table: "Hospitalizaciones",
                columns: new[] { "PacienteUuid", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_Hospitalizaciones_ReservaCamaId",
                table: "Hospitalizaciones",
                column: "ReservaCamaId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicacionesMedicas_HospitalizacionId",
                table: "IndicacionesMedicas",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosPostoperatorios_FolioIngreso",
                table: "IngresosPostoperatorios",
                column: "FolioIngreso",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngresosPostoperatorios_HospitalizacionId",
                table: "IngresosPostoperatorios",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosPostoperatorios_ModuloOrigen_ClaveOrigen",
                table: "IngresosPostoperatorios",
                columns: new[] { "ModuloOrigen", "ClaveOrigen" },
                unique: true,
                filter: "[ClaveOrigen] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IngresosPostoperatorios_ReservaCamaId",
                table: "IngresosPostoperatorios",
                column: "ReservaCamaId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasHistorial_HospitalizacionId",
                table: "NotasHistorial",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescripciones_HospitalizacionId",
                table: "Prescripciones",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedimientos_HospitalizacionId",
                table: "Procedimientos",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosCuidado_HospitalizacionId",
                table: "RegistrosCuidado",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasCama_CamaId",
                table: "ReservasCama",
                column: "CamaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasCama_FolioReserva",
                table: "ReservasCama",
                column: "FolioReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReservasCama_ModuloOrigen_ClaveOrigen",
                table: "ReservasCama",
                columns: new[] { "ModuloOrigen", "ClaveOrigen" },
                unique: true,
                filter: "[ClaveOrigen] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasCama_ModuloOrigen_FolioReferencia",
                table: "ReservasCama",
                columns: new[] { "ModuloOrigen", "FolioReferencia" });

            migrationBuilder.CreateIndex(
                name: "IX_SignosVitales_HospitalizacionId",
                table: "SignosVitales",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesExternas_CamaId",
                table: "SolicitudesExternas",
                column: "CamaId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesExternas_EstadoEnvio",
                table: "SolicitudesExternas",
                column: "EstadoEnvio");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesExternas_FolioReferencia",
                table: "SolicitudesExternas",
                column: "FolioReferencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesExternas_HospitalizacionId",
                table: "SolicitudesExternas",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Transfusiones_FolioEntrega_UnidadUid",
                table: "Transfusiones",
                columns: new[] { "FolioEntrega", "UnidadUid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transfusiones_HospitalizacionId",
                table: "Transfusiones",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Transfusiones_SolicitudSangreId",
                table: "Transfusiones",
                column: "SolicitudSangreId");

            migrationBuilder.CreateIndex(
                name: "IX_TrasladosCama_CamaDestinoId",
                table: "TrasladosCama",
                column: "CamaDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_TrasladosCama_CamaOrigenId",
                table: "TrasladosCama",
                column: "CamaOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_TrasladosCama_HospitalizacionId",
                table: "TrasladosCama",
                column: "HospitalizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValoracionesPostoperatorias_HospitalizacionId",
                table: "ValoracionesPostoperatorias",
                column: "HospitalizacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdministracionesMedicamento");

            migrationBuilder.DropTable(
                name: "AsignacionesEnfermeria");

            migrationBuilder.DropTable(
                name: "ConsumosAlimento");

            migrationBuilder.DropTable(
                name: "Diagnosticos");

            migrationBuilder.DropTable(
                name: "Dietas");

            migrationBuilder.DropTable(
                name: "EntregasTurno");

            migrationBuilder.DropTable(
                name: "EvaluacionesRiesgo");

            migrationBuilder.DropTable(
                name: "EventosAgenda");

            migrationBuilder.DropTable(
                name: "FoliosConsecutivos");

            migrationBuilder.DropTable(
                name: "IndicacionesMedicas");

            migrationBuilder.DropTable(
                name: "IngresosPostoperatorios");

            migrationBuilder.DropTable(
                name: "Procedimientos");

            migrationBuilder.DropTable(
                name: "RegistrosCuidado");

            migrationBuilder.DropTable(
                name: "SignosVitales");

            migrationBuilder.DropTable(
                name: "Transfusiones");

            migrationBuilder.DropTable(
                name: "TrasladosCama");

            migrationBuilder.DropTable(
                name: "ValoracionesPostoperatorias");

            migrationBuilder.DropTable(
                name: "Prescripciones");

            migrationBuilder.DropTable(
                name: "NotasHistorial");

            migrationBuilder.DropTable(
                name: "SolicitudesExternas");

            migrationBuilder.DropTable(
                name: "Hospitalizaciones");

            migrationBuilder.DropTable(
                name: "ReservasCama");

            migrationBuilder.DropTable(
                name: "Camas");

            migrationBuilder.DropTable(
                name: "Habitaciones");
        }
    }
}

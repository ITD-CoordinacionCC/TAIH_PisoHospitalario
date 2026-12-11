IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [EntregasTurno] (
        [Id] uniqueidentifier NOT NULL,
        [Turno] nvarchar(200) NOT NULL,
        [Fecha] date NOT NULL,
        [EntregaUuid] uniqueidentifier NULL,
        [Observaciones] nvarchar(max) NOT NULL,
        [FechaEntrega] datetime2 NOT NULL,
        [RecibeUuid] uniqueidentifier NULL,
        [FechaRecepcion] datetime2 NULL,
        [ObservacionesRecepcion] nvarchar(max) NULL,
        CONSTRAINT [PK_EntregasTurno] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [FoliosConsecutivos] (
        [Id] uniqueidentifier NOT NULL,
        [Prefijo] nvarchar(10) NOT NULL,
        [Anio] int NOT NULL,
        [Ultimo] int NOT NULL,
        CONSTRAINT [PK_FoliosConsecutivos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Habitaciones] (
        [Id] uniqueidentifier NOT NULL,
        [Numero] nvarchar(20) NOT NULL,
        [Activa] bit NOT NULL,
        CONSTRAINT [PK_Habitaciones] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Camas] (
        [Id] uniqueidentifier NOT NULL,
        [HabitacionId] uniqueidentifier NOT NULL,
        [Numero] nvarchar(20) NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        [Activa] bit NOT NULL,
        CONSTRAINT [PK_Camas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Camas_Habitaciones_HabitacionId] FOREIGN KEY ([HabitacionId]) REFERENCES [Habitaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [ReservasCama] (
        [Id] uniqueidentifier NOT NULL,
        [FolioReserva] nvarchar(30) NOT NULL,
        [ModuloOrigen] nvarchar(10) NOT NULL,
        [ClaveOrigen] uniqueidentifier NULL,
        [FolioReferencia] nvarchar(30) NOT NULL,
        [PacienteUuid] uniqueidentifier NOT NULL,
        [Servicio] nvarchar(30) NOT NULL,
        [FechaIngresoEstimada] datetime2 NOT NULL,
        [MedicoSolicitanteUuid] uniqueidentifier NULL,
        [DiagnosticoIngreso] nvarchar(500) NULL,
        [Motivo] nvarchar(500) NULL,
        [Prioridad] nvarchar(10) NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        [CamaId] uniqueidentifier NULL,
        [FechaSolicitud] datetime2 NOT NULL,
        [FechaAsignacion] datetime2 NULL,
        [FechaIngreso] datetime2 NULL,
        [MotivoRechazo] nvarchar(500) NULL,
        CONSTRAINT [PK_ReservasCama] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ReservasCama_Camas_CamaId] FOREIGN KEY ([CamaId]) REFERENCES [Camas] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Hospitalizaciones] (
        [Id] uniqueidentifier NOT NULL,
        [FolioHospitalizacion] nvarchar(30) NOT NULL,
        [ReservaCamaId] uniqueidentifier NULL,
        [PacienteUuid] uniqueidentifier NOT NULL,
        [CamaId] uniqueidentifier NOT NULL,
        [Servicio] nvarchar(30) NOT NULL,
        [FechaIngreso] datetime2 NOT NULL,
        [FechaEgreso] datetime2 NULL,
        [Estado] nvarchar(20) NOT NULL,
        [TipoAlta] nvarchar(20) NULL,
        [ResumenAlta] nvarchar(max) NULL,
        [IndicacionesCasa] nvarchar(max) NULL,
        CONSTRAINT [PK_Hospitalizaciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Hospitalizaciones_Camas_CamaId] FOREIGN KEY ([CamaId]) REFERENCES [Camas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Hospitalizaciones_ReservasCama_ReservaCamaId] FOREIGN KEY ([ReservaCamaId]) REFERENCES [ReservasCama] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [AsignacionesEnfermeria] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NOT NULL,
        [Turno] nvarchar(200) NOT NULL,
        [Fecha] date NOT NULL,
        CONSTRAINT [PK_AsignacionesEnfermeria] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AsignacionesEnfermeria_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [ConsumosAlimento] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [Comida] nvarchar(200) NOT NULL,
        [PorcentajeConsumido] int NOT NULL,
        [Tolerancia] nvarchar(200) NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_ConsumosAlimento] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConsumosAlimento_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Dietas] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [MedicoUuid] uniqueidentifier NULL,
        [TipoDieta] nvarchar(200) NOT NULL,
        [Indicaciones] nvarchar(max) NULL,
        [Estado] nvarchar(200) NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaModificacion] datetime2 NULL,
        CONSTRAINT [PK_Dietas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Dietas_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [EvaluacionesRiesgo] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [Tipo] nvarchar(200) NOT NULL,
        [Puntaje] int NOT NULL,
        [Nivel] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_EvaluacionesRiesgo] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluacionesRiesgo_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [EventosAgenda] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [Tipo] nvarchar(200) NOT NULL,
        [FechaProgramada] datetime2 NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [ResponsableUuid] uniqueidentifier NULL,
        CONSTRAINT [PK_EventosAgenda] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EventosAgenda_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [IndicacionesMedicas] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [MedicoUuid] uniqueidentifier NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [Estado] nvarchar(200) NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaModificacion] datetime2 NULL,
        [ModificadoPorUuid] uniqueidentifier NULL,
        [Justificacion] nvarchar(max) NULL,
        CONSTRAINT [PK_IndicacionesMedicas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_IndicacionesMedicas_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [IngresosPostoperatorios] (
        [Id] uniqueidentifier NOT NULL,
        [FolioIngreso] nvarchar(30) NOT NULL,
        [ModuloOrigen] nvarchar(10) NOT NULL,
        [ClaveOrigen] uniqueidentifier NULL,
        [FolioReferencia] nvarchar(30) NOT NULL,
        [ReservaCamaId] uniqueidentifier NULL,
        [HospitalizacionId] uniqueidentifier NULL,
        [PacienteUuid] uniqueidentifier NOT NULL,
        [ProcedimientoRealizado] nvarchar(200) NOT NULL,
        [TipoAnestesia] nvarchar(200) NULL,
        [HoraSalidaSala] datetime2 NULL,
        [IndicacionesPostoperatorias] nvarchar(max) NULL,
        [EntregadoPorUuid] uniqueidentifier NULL,
        [Estado] nvarchar(20) NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        CONSTRAINT [PK_IngresosPostoperatorios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_IngresosPostoperatorios_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]),
        CONSTRAINT [FK_IngresosPostoperatorios_ReservasCama_ReservaCamaId] FOREIGN KEY ([ReservaCamaId]) REFERENCES [ReservasCama] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [NotasHistorial] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [MedicoUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [Evolucion] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_NotasHistorial] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NotasHistorial_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Prescripciones] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [MedicoUuid] uniqueidentifier NULL,
        [ClaveMedicamento] nvarchar(200) NOT NULL,
        [NombreMedicamento] nvarchar(200) NOT NULL,
        [Dosis] nvarchar(200) NOT NULL,
        [ViaAdministracion] nvarchar(200) NOT NULL,
        [FrecuenciaHoras] int NOT NULL,
        [DuracionDias] int NULL,
        [FechaInicio] datetime2 NOT NULL,
        [Estado] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_Prescripciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prescripciones_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Procedimientos] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [IndicadoPorUuid] uniqueidentifier NULL,
        [FechaIndicado] datetime2 NOT NULL,
        [RealizadoPorUuid] uniqueidentifier NULL,
        [FechaRealizado] datetime2 NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_Procedimientos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Procedimientos_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [RegistrosCuidado] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [Tipo] nvarchar(200) NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_RegistrosCuidado] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RegistrosCuidado_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [SignosVitales] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [FechaToma] datetime2 NOT NULL,
        [PresionSistolica] int NOT NULL,
        [PresionDiastolica] int NOT NULL,
        [FrecuenciaCardiaca] int NOT NULL,
        [FrecuenciaRespiratoria] int NOT NULL,
        [TemperaturaC] decimal(4,1) NOT NULL,
        [SaturacionO2] int NOT NULL,
        [PesoKg] decimal(5,2) NULL,
        [TallaCm] decimal(5,1) NULL,
        [FueraDeRango] bit NOT NULL,
        [Alertas] nvarchar(max) NULL,
        CONSTRAINT [PK_SignosVitales] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SignosVitales_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [SolicitudesExternas] (
        [Id] uniqueidentifier NOT NULL,
        [FolioReferencia] nvarchar(30) NOT NULL,
        [ClaveOrigen] uniqueidentifier NOT NULL,
        [Modulo] nvarchar(10) NOT NULL,
        [Tipo] nvarchar(30) NOT NULL,
        [HospitalizacionId] uniqueidentifier NULL,
        [PacienteUuid] uniqueidentifier NULL,
        [CamaId] uniqueidentifier NULL,
        [RutaEnvio] nvarchar(300) NOT NULL,
        [RutaConsulta] nvarchar(300) NULL,
        [CuerpoJson] nvarchar(max) NOT NULL,
        [FolioExterno] nvarchar(60) NULL,
        [EstadoExterno] nvarchar(40) NULL,
        [EstadoEnvio] nvarchar(20) NOT NULL,
        [UltimoError] nvarchar(max) NULL,
        [UltimaRespuestaJson] nvarchar(max) NULL,
        [Intentos] int NOT NULL,
        [FechaCreacion] datetime2 NOT NULL,
        [FechaActualizacion] datetime2 NULL,
        CONSTRAINT [PK_SolicitudesExternas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SolicitudesExternas_Camas_CamaId] FOREIGN KEY ([CamaId]) REFERENCES [Camas] ([Id]),
        CONSTRAINT [FK_SolicitudesExternas_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [TrasladosCama] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [CamaOrigenId] uniqueidentifier NOT NULL,
        [CamaDestinoId] uniqueidentifier NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Motivo] nvarchar(200) NULL,
        [PersonalUuid] uniqueidentifier NULL,
        CONSTRAINT [PK_TrasladosCama] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TrasladosCama_Camas_CamaDestinoId] FOREIGN KEY ([CamaDestinoId]) REFERENCES [Camas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TrasladosCama_Camas_CamaOrigenId] FOREIGN KEY ([CamaOrigenId]) REFERENCES [Camas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TrasladosCama_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [ValoracionesPostoperatorias] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [PersonalUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [EscalaDolor] int NOT NULL,
        [EstadoHerida] nvarchar(200) NOT NULL,
        [NivelConciencia] nvarchar(200) NOT NULL,
        [HayComplicacion] bit NOT NULL,
        [DescripcionComplicacion] nvarchar(max) NULL,
        CONSTRAINT [PK_ValoracionesPostoperatorias] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ValoracionesPostoperatorias_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Diagnosticos] (
        [Id] uniqueidentifier NOT NULL,
        [NotaHistorialId] uniqueidentifier NOT NULL,
        [CodigoCie10] nvarchar(10) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [Tipo] nvarchar(20) NOT NULL,
        [Certeza] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Diagnosticos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Diagnosticos_NotasHistorial_NotaHistorialId] FOREIGN KEY ([NotaHistorialId]) REFERENCES [NotasHistorial] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [AdministracionesMedicamento] (
        [Id] uniqueidentifier NOT NULL,
        [PrescripcionId] uniqueidentifier NOT NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [Fecha] datetime2 NOT NULL,
        [Aplicado] bit NOT NULL,
        [MotivoNoAplicado] nvarchar(200) NULL,
        CONSTRAINT [PK_AdministracionesMedicamento] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdministracionesMedicamento_Prescripciones_PrescripcionId] FOREIGN KEY ([PrescripcionId]) REFERENCES [Prescripciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE TABLE [Transfusiones] (
        [Id] uniqueidentifier NOT NULL,
        [HospitalizacionId] uniqueidentifier NOT NULL,
        [SolicitudSangreId] uniqueidentifier NOT NULL,
        [FolioEntrega] nvarchar(200) NOT NULL,
        [UnidadUid] nvarchar(200) NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaFin] datetime2 NULL,
        [EnfermeraUuid] uniqueidentifier NULL,
        [ReporteDestinoId] uniqueidentifier NULL,
        CONSTRAINT [PK_Transfusiones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Transfusiones_Hospitalizaciones_HospitalizacionId] FOREIGN KEY ([HospitalizacionId]) REFERENCES [Hospitalizaciones] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transfusiones_SolicitudesExternas_SolicitudSangreId] FOREIGN KEY ([SolicitudSangreId]) REFERENCES [SolicitudesExternas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_AdministracionesMedicamento_PrescripcionId] ON [AdministracionesMedicamento] ([PrescripcionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_AsignacionesEnfermeria_HospitalizacionId] ON [AsignacionesEnfermeria] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Camas_HabitacionId] ON [Camas] ([HabitacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Camas_Numero] ON [Camas] ([Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_ConsumosAlimento_HospitalizacionId] ON [ConsumosAlimento] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Diagnosticos_NotaHistorialId] ON [Diagnosticos] ([NotaHistorialId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Dietas_HospitalizacionId] ON [Dietas] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_EvaluacionesRiesgo_HospitalizacionId] ON [EvaluacionesRiesgo] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_EventosAgenda_HospitalizacionId] ON [EventosAgenda] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FoliosConsecutivos_Prefijo_Anio] ON [FoliosConsecutivos] ([Prefijo], [Anio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Habitaciones_Numero] ON [Habitaciones] ([Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Hospitalizaciones_CamaId] ON [Hospitalizaciones] ([CamaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Hospitalizaciones_FolioHospitalizacion] ON [Hospitalizaciones] ([FolioHospitalizacion]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Hospitalizaciones_PacienteUuid_Estado] ON [Hospitalizaciones] ([PacienteUuid], [Estado]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Hospitalizaciones_ReservaCamaId] ON [Hospitalizaciones] ([ReservaCamaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_IndicacionesMedicas_HospitalizacionId] ON [IndicacionesMedicas] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_IngresosPostoperatorios_FolioIngreso] ON [IngresosPostoperatorios] ([FolioIngreso]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_IngresosPostoperatorios_HospitalizacionId] ON [IngresosPostoperatorios] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_IngresosPostoperatorios_ModuloOrigen_ClaveOrigen] ON [IngresosPostoperatorios] ([ModuloOrigen], [ClaveOrigen]) WHERE [ClaveOrigen] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_IngresosPostoperatorios_ReservaCamaId] ON [IngresosPostoperatorios] ([ReservaCamaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_NotasHistorial_HospitalizacionId] ON [NotasHistorial] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Prescripciones_HospitalizacionId] ON [Prescripciones] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Procedimientos_HospitalizacionId] ON [Procedimientos] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_RegistrosCuidado_HospitalizacionId] ON [RegistrosCuidado] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_ReservasCama_CamaId] ON [ReservasCama] ([CamaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ReservasCama_FolioReserva] ON [ReservasCama] ([FolioReserva]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ReservasCama_ModuloOrigen_ClaveOrigen] ON [ReservasCama] ([ModuloOrigen], [ClaveOrigen]) WHERE [ClaveOrigen] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_ReservasCama_ModuloOrigen_FolioReferencia] ON [ReservasCama] ([ModuloOrigen], [FolioReferencia]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_SignosVitales_HospitalizacionId] ON [SignosVitales] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_SolicitudesExternas_CamaId] ON [SolicitudesExternas] ([CamaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_SolicitudesExternas_EstadoEnvio] ON [SolicitudesExternas] ([EstadoEnvio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SolicitudesExternas_FolioReferencia] ON [SolicitudesExternas] ([FolioReferencia]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_SolicitudesExternas_HospitalizacionId] ON [SolicitudesExternas] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Transfusiones_FolioEntrega_UnidadUid] ON [Transfusiones] ([FolioEntrega], [UnidadUid]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Transfusiones_HospitalizacionId] ON [Transfusiones] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_Transfusiones_SolicitudSangreId] ON [Transfusiones] ([SolicitudSangreId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_TrasladosCama_CamaDestinoId] ON [TrasladosCama] ([CamaDestinoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_TrasladosCama_CamaOrigenId] ON [TrasladosCama] ([CamaOrigenId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_TrasladosCama_HospitalizacionId] ON [TrasladosCama] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    CREATE INDEX [IX_ValoracionesPostoperatorias_HospitalizacionId] ON [ValoracionesPostoperatorias] ([HospitalizacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210205006_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210205006_Inicial', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EventosAgenda]') AND [c].[name] = N'Tipo');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [EventosAgenda] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [EventosAgenda] ALTER COLUMN [Tipo] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    ALTER TABLE [EventosAgenda] ADD [DuracionMinutos] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    ALTER TABLE [EventosAgenda] ADD [Estado] nvarchar(20) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    ALTER TABLE [EventosAgenda] ADD [FechaRealizado] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    ALTER TABLE [EventosAgenda] ADD [MotivoCambio] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    ALTER TABLE [EventosAgenda] ADD [Observaciones] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    CREATE TABLE [HorariosMedico] (
        [Id] uniqueidentifier NOT NULL,
        [MedicoUuid] uniqueidentifier NOT NULL,
        [Fecha] date NOT NULL,
        [HoraInicio] time NOT NULL,
        [HoraFin] time NOT NULL,
        CONSTRAINT [PK_HorariosMedico] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    CREATE INDEX [IX_EventosAgenda_ResponsableUuid_FechaProgramada] ON [EventosAgenda] ([ResponsableUuid], [FechaProgramada]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    CREATE INDEX [IX_HorariosMedico_MedicoUuid_Fecha] ON [HorariosMedico] ([MedicoUuid], [Fecha]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210210413_AgendaMedico'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210210413_AgendaMedico', N'10.0.16');
END;

COMMIT;
GO


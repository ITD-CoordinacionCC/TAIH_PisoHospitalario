/* =====================================================================
   Réplica de lectura de Piso Hospitalario (requisito 2 del profesor)

   hospital_piso          → base principal: escriben los comandos (CQRS)
   hospital_piso_lectura  → réplica: leen las consultas (CQRS)

   Usa replicación transaccional de SQL Server. Requisitos:
   - SQL Server Developer (Express NO permite publicar).
   - El servicio "Agente SQL Server" encendido.
   - Conectarte en SSMS con el nombre real del servidor (no "localhost").
   - Antes, correr 01_crear_tablas.sql en hospital_piso (o iniciar la API una vez).
   Si algo falla, el asistente de SSMS hace lo mismo: ver README.md.
   ===================================================================== */

USE master;
GO

/* 1. Distribuidor en el mismo servidor */
DECLARE @servidor sysname = @@SERVERNAME;
IF NOT EXISTS (SELECT 1 FROM sys.servers WHERE is_distributor = 1)
BEGIN
    EXEC sp_adddistributor @distributor = @servidor, @password = N'Distribuidor#2026';
    EXEC sp_adddistributiondb @database = N'distribution', @security_mode = 1;
    EXEC sp_adddistpublisher @publisher = @servidor, @distribution_db = N'distribution', @security_mode = 1;
END
GO

/* 2. Base de lectura vacía (la llena la réplica) */
IF DB_ID(N'hospital_piso_lectura') IS NULL
    CREATE DATABASE hospital_piso_lectura;
GO

/* 3. Publicar hospital_piso */
EXEC sp_replicationdboption @dbname = N'hospital_piso', @optname = N'publish', @value = N'true';
GO

USE hospital_piso;
GO

IF NOT EXISTS (SELECT 1 FROM syspublications WHERE name = N'PisoLectura')
BEGIN
    EXEC sp_addpublication
        @publication = N'PisoLectura',
        @status = N'active',
        @allow_push = N'true',
        @independent_agent = N'true',
        @immediate_sync = N'true',
        @repl_freq = N'continuous',
        @description = N'Réplica de lectura de Piso Hospitalario';
    EXEC sp_addpublication_snapshot @publication = N'PisoLectura', @publisher_security_mode = 1;
END
GO

/* 4. Todas las tablas del módulo (todas tienen llave primaria) */
DECLARE @tabla sysname;
DECLARE tablas CURSOR FOR
    SELECT name FROM sys.tables WHERE is_ms_shipped = 0 AND name <> N'sysdiagrams';
OPEN tablas;
FETCH NEXT FROM tablas INTO @tabla;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sysarticles WHERE name = @tabla)
        EXEC sp_addarticle @publication = N'PisoLectura', @article = @tabla, @source_owner = N'dbo', @source_object = @tabla;
    FETCH NEXT FROM tablas INTO @tabla;
END
CLOSE tablas;
DEALLOCATE tablas;
GO

/* 5. Suscripción push hacia hospital_piso_lectura */
DECLARE @servidor sysname = @@SERVERNAME;
IF NOT EXISTS (SELECT 1 FROM syssubscriptions s JOIN sysarticles a ON a.artid = s.artid WHERE s.dest_db = N'hospital_piso_lectura')
BEGIN
    EXEC sp_addsubscription @publication = N'PisoLectura', @subscriber = @servidor,
        @destination_db = N'hospital_piso_lectura', @subscription_type = N'Push', @sync_type = N'automatic';
    EXEC sp_addpushsubscription_agent @publication = N'PisoLectura', @subscriber = @servidor,
        @subscriber_db = N'hospital_piso_lectura', @subscriber_security_mode = 1;
END
GO

/* 6. Primera copia */
EXEC sp_startpublication_snapshot @publication = N'PisoLectura';
GO

/* Para comprobar: inserta algo en hospital_piso y búscalo en hospital_piso_lectura unos segundos después. */

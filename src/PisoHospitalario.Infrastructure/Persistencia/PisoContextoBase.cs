using Microsoft.EntityFrameworkCore;
using PisoHospitalario.Application.Comun;
using PisoHospitalario.Domain.Entidades;

namespace PisoHospitalario.Infrastructure.Persistencia;

/// <summary>Modelo de la base de Piso. Lo comparten la base principal y la réplica de lectura.</summary>
public abstract class PisoContextoBase(DbContextOptions options) : DbContext(options), IPisoDbContext
{
    public DbSet<Habitacion> Habitaciones => Set<Habitacion>();
    public DbSet<Cama> Camas => Set<Cama>();
    public DbSet<ReservaCama> ReservasCama => Set<ReservaCama>();
    public DbSet<Hospitalizacion> Hospitalizaciones => Set<Hospitalizacion>();
    public DbSet<IngresoPostoperatorio> IngresosPostoperatorios => Set<IngresoPostoperatorio>();
    public DbSet<TrasladoCama> TrasladosCama => Set<TrasladoCama>();
    public DbSet<AsignacionEnfermeria> AsignacionesEnfermeria => Set<AsignacionEnfermeria>();
    public DbSet<NotaHistorial> NotasHistorial => Set<NotaHistorial>();
    public DbSet<Diagnostico> Diagnosticos => Set<Diagnostico>();
    public DbSet<IndicacionMedica> IndicacionesMedicas => Set<IndicacionMedica>();
    public DbSet<SignoVital> SignosVitales => Set<SignoVital>();
    public DbSet<EntregaTurno> EntregasTurno => Set<EntregaTurno>();
    public DbSet<Prescripcion> Prescripciones => Set<Prescripcion>();
    public DbSet<AdministracionMedicamento> AdministracionesMedicamento => Set<AdministracionMedicamento>();
    public DbSet<ValoracionPostoperatoria> ValoracionesPostoperatorias => Set<ValoracionPostoperatoria>();
    public DbSet<Dieta> Dietas => Set<Dieta>();
    public DbSet<ConsumoAlimento> ConsumosAlimento => Set<ConsumoAlimento>();
    public DbSet<RegistroCuidado> RegistrosCuidado => Set<RegistroCuidado>();
    public DbSet<EvaluacionRiesgo> EvaluacionesRiesgo => Set<EvaluacionRiesgo>();
    public DbSet<Procedimiento> Procedimientos => Set<Procedimiento>();
    public DbSet<EventoAgenda> EventosAgenda => Set<EventoAgenda>();
    public DbSet<HorarioMedico> HorariosMedico => Set<HorarioMedico>();
    public DbSet<Transfusion> Transfusiones => Set<Transfusion>();
    public DbSet<SolicitudExterna> SolicitudesExternas => Set<SolicitudExterna>();
    public DbSet<FolioConsecutivo> FoliosConsecutivos => Set<FolioConsecutivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Habitacion>(e =>
        {
            e.Property(x => x.Numero).HasMaxLength(20);
            e.HasIndex(x => x.Numero).IsUnique();
            e.HasMany(x => x.Camas).WithOne(x => x.Habitacion).HasForeignKey(x => x.HabitacionId);
        });

        modelBuilder.Entity<Cama>(e =>
        {
            e.Property(x => x.Numero).HasMaxLength(20);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasIndex(x => x.Numero).IsUnique();
        });

        modelBuilder.Entity<ReservaCama>(e =>
        {
            e.Property(x => x.FolioReserva).HasMaxLength(30);
            e.Property(x => x.ModuloOrigen).HasMaxLength(10);
            e.Property(x => x.FolioReferencia).HasMaxLength(30);
            e.Property(x => x.Servicio).HasMaxLength(30);
            e.Property(x => x.Prioridad).HasMaxLength(10);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.DiagnosticoIngreso).HasMaxLength(500);
            e.Property(x => x.Motivo).HasMaxLength(500);
            e.Property(x => x.MotivoRechazo).HasMaxLength(500);
            e.HasIndex(x => x.FolioReserva).IsUnique();
            // Pedidos repetidos.
            e.HasIndex(x => new { x.ModuloOrigen, x.ClaveOrigen }).IsUnique().HasFilter("[ClaveOrigen] IS NOT NULL");
            e.HasIndex(x => new { x.ModuloOrigen, x.FolioReferencia });
            e.HasOne(x => x.Cama).WithMany().HasForeignKey(x => x.CamaId);
        });

        modelBuilder.Entity<Hospitalizacion>(e =>
        {
            e.Property(x => x.FolioHospitalizacion).HasMaxLength(30);
            e.Property(x => x.Servicio).HasMaxLength(30);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.TipoAlta).HasMaxLength(20);
            e.HasIndex(x => x.FolioHospitalizacion).IsUnique();
            e.HasIndex(x => new { x.PacienteUuid, x.Estado });
            e.HasOne(x => x.Cama).WithMany().HasForeignKey(x => x.CamaId);
            e.HasOne(x => x.ReservaCama).WithMany().HasForeignKey(x => x.ReservaCamaId);
        });

        modelBuilder.Entity<IngresoPostoperatorio>(e =>
        {
            e.Property(x => x.FolioIngreso).HasMaxLength(30);
            e.Property(x => x.ModuloOrigen).HasMaxLength(10);
            e.Property(x => x.FolioReferencia).HasMaxLength(30);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasIndex(x => x.FolioIngreso).IsUnique();
            e.HasIndex(x => new { x.ModuloOrigen, x.ClaveOrigen }).IsUnique().HasFilter("[ClaveOrigen] IS NOT NULL");
            e.HasOne<ReservaCama>().WithMany().HasForeignKey(x => x.ReservaCamaId);
            e.HasOne<Hospitalizacion>().WithMany().HasForeignKey(x => x.HospitalizacionId);
        });

        modelBuilder.Entity<TrasladoCama>(e =>
        {
            e.HasOne<Hospitalizacion>().WithMany().HasForeignKey(x => x.HospitalizacionId);
            e.HasOne<Cama>().WithMany().HasForeignKey(x => x.CamaOrigenId);
            e.HasOne<Cama>().WithMany().HasForeignKey(x => x.CamaDestinoId);
        });

        modelBuilder.Entity<NotaHistorial>(e =>
        {
            e.HasOne<Hospitalizacion>().WithMany().HasForeignKey(x => x.HospitalizacionId);
            e.HasMany(x => x.Diagnosticos).WithOne().HasForeignKey(x => x.NotaHistorialId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Diagnostico>(e =>
        {
            e.Property(x => x.CodigoCie10).HasMaxLength(10);
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.Certeza).HasMaxLength(20);
        });

        modelBuilder.Entity<SignoVital>(e =>
        {
            e.Property(x => x.TemperaturaC).HasPrecision(4, 1);
            e.Property(x => x.PesoKg).HasPrecision(5, 2);
            e.Property(x => x.TallaCm).HasPrecision(5, 1);
        });

        modelBuilder.Entity<AdministracionMedicamento>(e =>
            e.HasOne<Prescripcion>().WithMany().HasForeignKey(x => x.PrescripcionId));

        modelBuilder.Entity<Transfusion>(e =>
        {
            e.HasOne<SolicitudExterna>().WithMany().HasForeignKey(x => x.SolicitudSangreId);
            e.HasIndex(x => new { x.FolioEntrega, x.UnidadUid }).IsUnique();
        });

        modelBuilder.Entity<SolicitudExterna>(e =>
        {
            e.Property(x => x.FolioReferencia).HasMaxLength(30);
            e.Property(x => x.Modulo).HasMaxLength(10);
            e.Property(x => x.Tipo).HasMaxLength(30);
            e.Property(x => x.RutaEnvio).HasMaxLength(300);
            e.Property(x => x.RutaConsulta).HasMaxLength(300);
            e.Property(x => x.FolioExterno).HasMaxLength(60);
            e.Property(x => x.EstadoExterno).HasMaxLength(40);
            e.Property(x => x.EstadoEnvio).HasMaxLength(20);
            e.HasIndex(x => x.FolioReferencia).IsUnique();
            e.HasIndex(x => x.EstadoEnvio);
            e.HasOne<Cama>().WithMany().HasForeignKey(x => x.CamaId);
        });

        modelBuilder.Entity<EventoAgenda>(e =>
        {
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.MotivoCambio).HasMaxLength(500);
            e.HasIndex(x => new { x.ResponsableUuid, x.FechaProgramada });
        });

        modelBuilder.Entity<HorarioMedico>(e => e.HasIndex(x => new { x.MedicoUuid, x.Fecha }));

        modelBuilder.Entity<FolioConsecutivo>(e =>
        {
            e.Property(x => x.Prefijo).HasMaxLength(10);
            e.HasIndex(x => new { x.Prefijo, x.Anio }).IsUnique();
        });

        // Las tablas de la estancia cuelgan de la hospitalización.
        foreach (var tipo in new[] { typeof(AsignacionEnfermeria), typeof(IndicacionMedica), typeof(SignoVital), typeof(Prescripcion),
                     typeof(ValoracionPostoperatoria), typeof(Dieta), typeof(ConsumoAlimento), typeof(RegistroCuidado),
                     typeof(EvaluacionRiesgo), typeof(Procedimiento), typeof(EventoAgenda), typeof(Transfusion), typeof(SolicitudExterna) })
        {
            modelBuilder.Entity(tipo).HasOne(typeof(Hospitalizacion)).WithMany().HasForeignKey("HospitalizacionId");
        }

        // Textos sin largo indicado: 200 caracteres, salvo los de texto libre.
        var textoLibre = new[] { "Evolucion", "Descripcion", "Observaciones", "Indicaciones", "ResumenAlta", "IndicacionesCasa",
            "CuerpoJson", "UltimaRespuestaJson", "UltimoError", "Alertas", "Justificacion", "IndicacionesPostoperatorias",
            "DescripcionComplicacion", "ObservacionesRecepcion" };
        foreach (var entidad in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propiedad in entidad.GetProperties().Where(p => p.ClrType == typeof(string) && p.GetMaxLength() is null))
            {
                if (!textoLibre.Contains(propiedad.Name)) propiedad.SetMaxLength(200);
            }
            // Sin borrados en cascada (SQL Server no permite varias rutas), salvo los diagnósticos de una nota.
            foreach (var fk in entidad.GetForeignKeys().Where(f => f.DeleteBehavior == DeleteBehavior.Cascade && f.DeclaringEntityType.ClrType != typeof(Diagnostico)))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}

/// <summary>Base principal (hospital_piso). La usan los comandos.</summary>
public sealed class PisoEscrituraContext(DbContextOptions<PisoEscrituraContext> options) : PisoContextoBase(options), IPisoEscritura;

/// <summary>Réplica de lectura (hospital_piso_lectura). La usan las consultas y no guarda cambios.</summary>
public sealed class PisoLecturaContext : PisoContextoBase, IPisoLectura
{
    public PisoLecturaContext(DbContextOptions<PisoLecturaContext> options) : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess) =>
        throw new InvalidOperationException("La réplica de lectura no guarda cambios. Usa la base principal.");

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("La réplica de lectura no guarda cambios. Usa la base principal.");
}

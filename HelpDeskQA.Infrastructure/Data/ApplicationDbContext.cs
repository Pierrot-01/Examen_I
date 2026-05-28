using HelpDeskQA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskQA.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();

    public DbSet<HistorialIncidencia> HistorialIncidencias => Set<HistorialIncidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tabla Usuarios
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.Correo)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(u => u.Rol)
                .IsRequired();

            entity.Property(u => u.Activo)
                .IsRequired();
        });

        // Tabla Incidencias
        modelBuilder.Entity<Incidencia>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Titulo)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(i => i.Descripcion)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(i => i.Categoria)
                .IsRequired();

            entity.Property(i => i.Prioridad)
                .IsRequired();

            entity.Property(i => i.Estado)
                .IsRequired();

            entity.Property(i => i.Ambiente)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(i => i.SolucionAplicada)
                .HasMaxLength(1000);

            entity.Property(i => i.FechaCreacion)
                .IsRequired();

            entity.HasOne(i => i.UsuarioSolicitante)
                .WithMany(u => u.IncidenciasSolicitadas)
                .HasForeignKey(i => i.UsuarioSolicitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.TecnicoAsignado)
                .WithMany(u => u.IncidenciasAsignadas)
                .HasForeignKey(i => i.TecnicoAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla HistorialIncidencias
        modelBuilder.Entity<HistorialIncidencia>(entity =>
        {
            entity.HasKey(h => h.Id);

            entity.Property(h => h.EstadoAnterior)
                .IsRequired();

            entity.Property(h => h.EstadoNuevo)
                .IsRequired();

            entity.Property(h => h.Comentario)
                .HasMaxLength(500);

            entity.Property(h => h.FechaCambio)
                .IsRequired();

            entity.HasOne(h => h.Incidencia)
                .WithMany(i => i.Historial)
                .HasForeignKey(h => h.IncidenciaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.UsuarioResponsable)
                .WithMany(u => u.HistorialesRegistrados)
                .HasForeignKey(h => h.UsuarioResponsableId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
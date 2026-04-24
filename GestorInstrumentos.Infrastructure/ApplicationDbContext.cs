using Microsoft.EntityFrameworkCore;
using GestorInstrumentos.Domain.Entities;

namespace GestorInstrumentos.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Instrumento> Instrumentos { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Instructor> Instructores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Esto asegura que el campo Precio sea compatible con SQL Server
            modelBuilder.Entity<Instrumento>()
                .Property(i => i.Precio)
                .HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}
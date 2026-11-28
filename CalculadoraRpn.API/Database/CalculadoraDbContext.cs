using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Database
{
    // Contexto de Entity Framework Core que mapea las entidades con las tablas de SQLite
    public class CalculadoraDbContext : DbContext
    {
        public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options) : base(options)
        {
        }

        public DbSet<OperacionEntity> Operaciones { get; set; }
        public DbSet<PasoEntity> Pasos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura la relación uno a muchos y el borrado en cascada de los pasos al eliminar una operación
            modelBuilder.Entity<OperacionEntity>()
                .HasMany(o => o.Pasos)
                .WithOne(p => p.Operacion)
                .HasForeignKey(p => p.OperacionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

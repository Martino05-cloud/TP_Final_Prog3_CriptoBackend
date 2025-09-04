using Microsoft.EntityFrameworkCore;

namespace SistemaCriptomonedas.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Transacciones> Transaccion { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transacciones>(entity =>
            {
                entity.Property(e => e.PesosArs).HasPrecision(18, 6);
                entity.Property(e => e.cantidadCripto).HasPrecision(18, 8);
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(e => e.Nombre)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasMaxLength(100)
                      .IsRequired();
            });
        }
    }
}

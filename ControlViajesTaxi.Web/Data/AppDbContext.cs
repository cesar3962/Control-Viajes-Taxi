using ControlViajesTaxi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ControlViajesTaxi.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Chofer> Choferes { get; set; }
        public DbSet<Viaje> Viajes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Viaje>()
                .HasDiscriminator<TipoViaje>("TipoViaje")
                .HasValue<ViajeLocal>(TipoViaje.Local)
                .HasValue<ViajeFueraCiudad>(TipoViaje.FueraCiudad);
        }
    }
}
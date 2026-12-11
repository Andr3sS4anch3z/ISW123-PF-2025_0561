using Microsoft.EntityFrameworkCore;

namespace Salon_Rosa.Datos
{
    public class SalonRosaContext : DbContext
    {
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Estilista> Estilistas => Set<Estilista>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Cita> Citas => Set<Cita>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=" + ConexionBD.RutaBaseDatos);
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Cliente>(e =>
            {
                e.ToTable("CLIENTE");
                e.HasKey(x => x.Cod_Cliente);
                e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
                e.Property(x => x.Apellido).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefono).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Telefono).IsUnique();
            });

            mb.Entity<Estilista>(e =>
            {
                e.ToTable("ESTILISTA");
                e.HasKey(x => x.Cod_Estilista);
                e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
                e.Property(x => x.Apellido).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefono).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Telefono).IsUnique();
            });

            mb.Entity<Servicio>(e =>
            {
                e.ToTable("SERVICIO");
                e.HasKey(x => x.Cod_Servicio);
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.HasIndex(x => x.Nombre).IsUnique();
            });

            mb.Entity<Cita>(e =>
            {
                e.ToTable("CITA");
                e.HasKey(x => x.Cod_Cita);
                e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
                e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.Cod_Cliente).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Estilista>().WithMany().HasForeignKey(x => x.Cod_Estilista).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Servicio>().WithMany().HasForeignKey(x => x.Cod_Servicio).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

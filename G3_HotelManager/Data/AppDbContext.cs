using G3_HotelManager.Models;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Reserva> Reservas  { get; set; }
        public DbSet<Servicio> Servicios  { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>().HasOne(r => r.Rol).WithMany(y => y.Usuarios).HasForeignKey(r => r.RolId);
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id=1, Nombre="Administrador", Descripcion="Acceso a todo"},
                new Rol { Id=2, Nombre="Recepcion", Descripcion="Acceso a Reserva,Habitaciones"},
                new Rol { Id=3, Nombre="Cliente", Descripcion="Acceso a Reservas, Habitaciones"},
                new Rol { Id=4, Nombre="Mantenimiento", Descripcion="Acceso a habitaciones"},
                new Rol { Id=5, Nombre="Supervisor", Descripcion="Puede ver todo, pero no modificar"}
                );
            modelBuilder.Entity<Reserva>().HasOne(a=>a.Usuario).WithMany(b=>b.Reservas).HasForeignKey(a=>a.UsuarioId);
            modelBuilder.Entity<Reserva>().HasOne(a=>a.Habitacion).WithMany(b=>b.Reservas).HasForeignKey(a=>a.HabitacionId);
            modelBuilder.Entity<Reserva>().HasOne(r => r.Factura).WithOne(f => f.Reserva).HasForeignKey<Factura>(f => f.ReservaId); 
            modelBuilder.Entity<Pago>().HasOne(a=>a.Factura).WithMany(b=>b.Pagos).HasForeignKey(a=>a.FacturaId);
            modelBuilder.Entity<Reserva>().HasOne(a=>a.Servicio).WithMany(b=>b.Reservas).HasForeignKey(a=>a.ServicioId);

            //Validaciones para el usuario
            modelBuilder.Entity<Usuario>().Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<Usuario>().Property(u => u.Correo).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Correo).IsUnique();

            //Validacion para la factura
            modelBuilder.Entity<Factura>().Property(f => f.Total).HasColumnType("decimal(18,2)"); 
            modelBuilder.Entity<Factura>().Property(f => f.MetodoPago).HasMaxLength(50).IsRequired();

            //Validaciones para la reserva
            modelBuilder.Entity<Reserva>().Property(r => r.Estado).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<Reserva>().Property(r => r.UsuarioId).IsRequired();
            modelBuilder.Entity<Reserva>().Property(r => r.HabitacionId).IsRequired();

        }
    }
}

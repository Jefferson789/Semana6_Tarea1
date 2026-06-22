using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Semana4_Tarea1.Models;

namespace Semana4_Tarea1.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {        
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Almacen> Almacenes { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
                        
            builder.Entity<Inventario>()
                .HasOne(i => i.Producto)
                .WithMany(p => p.Inventarios)
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
                       
            builder.Entity<Inventario>()
                .HasOne(i => i.Almacen)
                .WithMany(a => a.Inventarios)
                .HasForeignKey(i => i.AlmacenId)
                .OnDelete(DeleteBehavior.Restrict);
                       
            builder.Entity<Movimiento>()
                .HasOne(m => m.Inventario)
                .WithMany(i => i.Movimientos)
                .HasForeignKey(m => m.InventarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Movimiento>()
                .HasOne(m => m.Proveedor)
                .WithMany(p => p.Movimientos)
                .HasForeignKey(m => m.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}

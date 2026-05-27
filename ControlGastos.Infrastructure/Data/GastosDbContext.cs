using ControlGastos.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ControlGastos.Infrastructure.Data;

public class GastosDbContext : IdentityDbContext<ApplicationUser>
{
    public GastosDbContext(DbContextOptions<GastosDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Transaccion> Transacciones => Set<Transaccion>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Categoria
        builder.Entity<Categoria>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
            e.Property(x => x.Tipo).IsRequired();
            e.Property(x => x.UsuarioId).IsRequired();
        });

        // Transaccion
        builder.Entity<Transaccion>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Monto).HasColumnType("decimal(18,2)").IsRequired();
            e.Property(x => x.Fecha).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(300);
            e.Property(x => x.UsuarioId).IsRequired();

            // Relación: Categoria -> Transacciones
            e.HasOne(x => x.Categoria)
             .WithMany(c => c.Transacciones)
             .HasForeignKey(x => x.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Marca).HasMaxLength(100);
        builder.Property(p => p.Temporada).HasMaxLength(50);
        builder.Property(p => p.Coleccion).HasMaxLength(100);
        builder.Property(p => p.Descripcion).HasMaxLength(1000);

        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Variantes)
            .WithOne(v => v.Producto)
            .HasForeignKey(v => v.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.Nombre);
        builder.HasIndex(p => p.Temporada);
    }
}

public class ProductoVarianteConfiguration : IEntityTypeConfiguration<ProductoVariante>
{
    public void Configure(EntityTypeBuilder<ProductoVariante> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Talla).HasMaxLength(20).IsRequired();
        builder.Property(v => v.Color).HasMaxLength(50).IsRequired();
        builder.Property(v => v.CodigoBarras).HasMaxLength(30);
        builder.Property(v => v.PrecioVenta).HasColumnType("numeric(12,2)");
        builder.Property(v => v.CostoPromedio).HasColumnType("numeric(12,2)");
        builder.Property(v => v.FotoUrl).HasMaxLength(500);

        builder.HasIndex(v => v.CodigoBarras).IsUnique().HasFilter("\"CodigoBarras\" IS NOT NULL");
        builder.HasIndex(v => new { v.ProductoId, v.Talla, v.Color }).IsUnique();
    }
}

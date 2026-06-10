using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaRopa.Domain.Entities;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Infrastructure.Persistence.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.NumeroVenta).HasMaxLength(30).IsRequired();
        builder.Property(v => v.Subtotal).HasColumnType("numeric(12,2)");
        builder.Property(v => v.DescuentoTotal).HasColumnType("numeric(12,2)");
        builder.Property(v => v.BaseImponible).HasColumnType("numeric(12,2)");
        builder.Property(v => v.Igv).HasColumnType("numeric(12,2)");
        builder.Property(v => v.Total).HasColumnType("numeric(12,2)");
        builder.Property(v => v.Estado).HasConversion<int>();
        builder.Property(v => v.Observaciones).HasMaxLength(500);

        builder.HasOne(v => v.Cliente)
            .WithMany(c => c.Ventas)
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(v => v.Detalles)
            .WithOne()
            .HasForeignKey(d => d.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Pagos)
            .WithOne()
            .HasForeignKey(p => p.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Comprobante)
            .WithOne()
            .HasForeignKey<Comprobante>(c => c.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => v.NumeroVenta).IsUnique();
        builder.HasIndex(v => new { v.SucursalId, v.FechaVenta });
        builder.HasIndex(v => v.Estado);
    }
}

public class VentaDetalleConfiguration : IEntityTypeConfiguration<VentaDetalle>
{
    public void Configure(EntityTypeBuilder<VentaDetalle> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.PrecioUnitario).HasColumnType("numeric(12,2)");
        builder.Property(d => d.DescuentoItem).HasColumnType("numeric(12,2)");
        builder.Ignore(d => d.Subtotal);

        builder.HasOne(d => d.ProductoVariante)
            .WithMany()
            .HasForeignKey(d => d.ProductoVarianteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class VentaPagoConfiguration : IEntityTypeConfiguration<VentaPago>
{
    public void Configure(EntityTypeBuilder<VentaPago> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Monto).HasColumnType("numeric(12,2)");
        builder.Property(p => p.Metodo).HasConversion<int>();
        builder.Property(p => p.Referencia).HasMaxLength(100);
        builder.HasIndex(p => p.VentaId);
    }
}

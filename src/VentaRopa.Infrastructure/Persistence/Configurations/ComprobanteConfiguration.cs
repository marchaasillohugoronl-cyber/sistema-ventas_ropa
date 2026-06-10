using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Infrastructure.Persistence.Configurations;

public class ComprobanteConfiguration : IEntityTypeConfiguration<Comprobante>
{
    public void Configure(EntityTypeBuilder<Comprobante> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Serie).HasMaxLength(4).IsRequired();
        builder.Property(c => c.Tipo).HasConversion<int>();
        builder.Property(c => c.Estado).HasConversion<int>();
        builder.Property(c => c.HashCdr).HasMaxLength(100);
        builder.Property(c => c.LinkSunat).HasMaxLength(500);
        builder.Property(c => c.MotivoNotaCredito).HasMaxLength(300);
        builder.Ignore(c => c.NumeroCompleto);

        builder.HasIndex(c => new { c.Serie, c.Correlativo, c.Tipo }).IsUnique();
        builder.HasIndex(c => c.Estado);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).UseIdentityColumn();
        builder.Property(a => a.Accion).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Entidad).HasMaxLength(100).IsRequired();
        builder.Property(a => a.EntidadId).HasMaxLength(50);
        builder.Property(a => a.NombreUsuario).HasMaxLength(150);
        builder.Property(a => a.Ip).HasMaxLength(45);
        builder.ToTable("AuditLogs");
        builder.HasIndex(a => new { a.UsuarioId, a.FechaHora });
        builder.HasIndex(a => a.FechaHora);
    }
}

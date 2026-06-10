using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Nombres).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Apellidos).HasMaxLength(100).IsRequired();
        builder.Property(c => c.NumeroDocumento).HasMaxLength(20).IsRequired();
        builder.Property(c => c.Telefono).HasMaxLength(15);
        builder.Property(c => c.Email).HasMaxLength(150);
        builder.Property(c => c.TallasHabituales).HasMaxLength(200);
        builder.Property(c => c.CodigoQr).HasMaxLength(50);
        builder.Property(c => c.TotalGastado).HasColumnType("numeric(14,2)");
        builder.Property(c => c.TipoDocumento).HasConversion<int>();

        builder.Ignore(c => c.NombreCompleto);
        builder.Ignore(c => c.EsCumpleanos);
        builder.Ignore(c => c.EsFrecuente);
        builder.Ignore(c => c.EsInactivo);
        builder.Ignore(c => c.EsTicketAlto);

        builder.HasIndex(c => c.NumeroDocumento).IsUnique();
        builder.HasIndex(c => c.CodigoQr);
        builder.HasIndex(c => c.Telefono);
    }
}

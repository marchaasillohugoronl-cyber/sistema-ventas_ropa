using Microsoft.EntityFrameworkCore;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Sucursal> Sucursales { get; }
    DbSet<Categoria> Categorias { get; }
    DbSet<Producto> Productos { get; }
    DbSet<ProductoVariante> ProductoVariantes { get; }
    DbSet<Cliente> Clientes { get; }
    DbSet<Venta> Ventas { get; }
    DbSet<VentaDetalle> VentaDetalles { get; }
    DbSet<VentaPago> VentaPagos { get; }
    DbSet<VentaCredito> VentaCreditos { get; }
    DbSet<Comprobante> Comprobantes { get; }
    DbSet<Proveedor> Proveedores { get; }
    DbSet<OrdenCompra> OrdenesCompra { get; }
    DbSet<CierreCaja> CierresCaja { get; }
    DbSet<Usuario> Usuarios { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

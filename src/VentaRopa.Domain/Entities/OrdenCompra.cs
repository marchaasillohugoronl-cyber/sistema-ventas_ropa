using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Domain.Entities;

public class OrdenCompra : BaseEntity
{
    public string NumeroOrden { get; private set; } = string.Empty;
    public Guid ProveedorId { get; private set; }
    public Proveedor? Proveedor { get; private set; }
    public Guid SucursalId { get; private set; }
    public EstadoOrdenCompra Estado { get; private set; }
    public DateTime FechaOrden { get; private set; }
    public DateTime? FechaEntregaEstimada { get; private set; }
    public DateTime? FechaRecepcion { get; private set; }
    public decimal Total { get; private set; }
    public string? Observaciones { get; private set; }

    private readonly List<OrdenCompraDetalle> _detalles = [];
    public IReadOnlyCollection<OrdenCompraDetalle> Detalles => _detalles.AsReadOnly();

    private OrdenCompra() { }

    public static OrdenCompra Crear(Guid proveedorId, Guid sucursalId, DateTime? fechaEntrega = null,
        string? observaciones = null)
    {
        return new OrdenCompra
        {
            NumeroOrden = $"OC{DateTime.UtcNow:yyyyMMddHHmm}{Random.Shared.Next(10, 99)}",
            ProveedorId = proveedorId,
            SucursalId = sucursalId,
            Estado = EstadoOrdenCompra.Borrador,
            FechaOrden = DateTime.UtcNow,
            FechaEntregaEstimada = fechaEntrega,
            Observaciones = observaciones
        };
    }

    public OrdenCompraDetalle AgregarDetalle(Guid varianteId, int cantidad, decimal precioUnitario)
    {
        if (Estado != EstadoOrdenCompra.Borrador)
            throw new InvalidOperationException("Solo se pueden modificar órdenes en borrador.");

        var detalle = OrdenCompraDetalle.Crear(Id, varianteId, cantidad, precioUnitario);
        _detalles.Add(detalle);
        Total = _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
        return detalle;
    }

    public void Enviar() { Estado = EstadoOrdenCompra.Enviada; MarcarModificado(); }

    public void Recibir()
    {
        Estado = EstadoOrdenCompra.Recibida;
        FechaRecepcion = DateTime.UtcNow;
        MarcarModificado();
    }

    public void Cancelar() { Estado = EstadoOrdenCompra.Cancelada; MarcarModificado(); }
}

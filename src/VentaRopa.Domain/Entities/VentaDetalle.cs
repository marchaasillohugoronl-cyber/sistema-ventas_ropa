using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class VentaDetalle : BaseEntity
{
    public Guid VentaId { get; private set; }
    public Guid ProductoVarianteId { get; private set; }
    public ProductoVariante? ProductoVariante { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal DescuentoItem { get; private set; }
    public decimal Subtotal => (PrecioUnitario * Cantidad) - DescuentoItem;

    private VentaDetalle() { }

    internal static VentaDetalle Crear(Guid ventaId, Guid varianteId, int cantidad,
        decimal precioUnitario, decimal descuento = 0)
    {
        if (cantidad <= 0) throw new ArgumentException("Cantidad debe ser mayor a cero.");
        if (precioUnitario < 0) throw new ArgumentException("Precio no puede ser negativo.");

        return new VentaDetalle
        {
            VentaId = ventaId,
            ProductoVarianteId = varianteId,
            Cantidad = cantidad,
            PrecioUnitario = precioUnitario,
            DescuentoItem = descuento
        };
    }
}

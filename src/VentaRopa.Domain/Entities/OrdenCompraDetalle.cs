using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class OrdenCompraDetalle : BaseEntity
{
    public Guid OrdenCompraId { get; internal set; }
    public Guid ProductoVarianteId { get; private set; }
    public ProductoVariante? ProductoVariante { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public int? CantidadRecibida { get; private set; }

    private OrdenCompraDetalle() { }

    internal static OrdenCompraDetalle Crear(Guid ordenId, Guid varianteId, int cantidad, decimal precio)
    {
        return new OrdenCompraDetalle
        {
            OrdenCompraId = ordenId,
            ProductoVarianteId = varianteId,
            Cantidad = cantidad,
            PrecioUnitario = precio
        };
    }

    public void RegistrarRecepcion(int cantidadRecibida) { CantidadRecibida = cantidadRecibida; }
}

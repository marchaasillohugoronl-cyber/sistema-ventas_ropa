using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Domain.Entities;

public class VentaPago : BaseEntity
{
    public Guid VentaId { get; private set; }
    public MetodoPago Metodo { get; private set; }
    public decimal Monto { get; private set; }
    public string? Referencia { get; private set; }

    private VentaPago() { }

    internal static VentaPago Crear(Guid ventaId, MetodoPago metodo, decimal monto, string? referencia = null)
    {
        return new VentaPago
        {
            VentaId = ventaId,
            Metodo = metodo,
            Monto = monto,
            Referencia = referencia
        };
    }
}

using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;
using VentaRopa.Domain.Events;

namespace VentaRopa.Domain.Entities;

public class Venta : BaseEntity
{
    public string NumeroVenta { get; private set; } = string.Empty;
    public Guid SucursalId { get; private set; }
    public Sucursal? Sucursal { get; private set; }
    public Guid? ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }
    public Guid UsuarioId { get; private set; }
    public EstadoVenta Estado { get; private set; }
    public DateTime FechaVenta { get; private set; }

    public decimal Subtotal { get; private set; }
    public decimal DescuentoTotal { get; private set; }
    public decimal BaseImponible { get; private set; }
    public decimal Igv { get; private set; }
    public decimal Total { get; private set; }

    public bool EsCredito { get; private set; }
    public string? Observaciones { get; private set; }

    private readonly List<VentaDetalle> _detalles = [];
    public IReadOnlyCollection<VentaDetalle> Detalles => _detalles.AsReadOnly();

    private readonly List<VentaPago> _pagos = [];
    public IReadOnlyCollection<VentaPago> Pagos => _pagos.AsReadOnly();

    private Venta() { }

    public static Venta Crear(Guid sucursalId, Guid usuarioId, Guid? clienteId = null)
    {
        return new Venta
        {
            NumeroVenta = $"V{DateTime.UtcNow:yyyyMMddHHmmss}",
            SucursalId = sucursalId,
            UsuarioId = usuarioId,
            ClienteId = clienteId,
            Estado = EstadoVenta.Pendiente,
            FechaVenta = DateTime.UtcNow
        };
    }

    public void AgregarItem(Guid varianteId, int cantidad, decimal precioUnitario, decimal descuento = 0)
    {
        if (Estado != EstadoVenta.Pendiente)
            throw new InvalidOperationException("No se puede modificar una venta ya confirmada.");

        var detalle = VentaDetalle.Crear(Id, varianteId, cantidad, precioUnitario, descuento);
        _detalles.Add(detalle);
        Recalcular();
    }

    public void AplicarDescuento(decimal descuento)
    {
        if (descuento < 0 || descuento > Subtotal)
            throw new ArgumentException("Descuento inválido.");
        DescuentoTotal = descuento;
        Recalcular();
    }

    public void AgregarPago(MetodoPago metodo, decimal monto, string? referencia = null)
    {
        if (monto <= 0) throw new ArgumentException("Monto debe ser mayor a cero.");
        _pagos.Add(VentaPago.Crear(Id, metodo, monto, referencia));
    }

    public void Confirmar()
    {
        if (Estado != EstadoVenta.Pendiente)
            throw new InvalidOperationException("Solo se pueden confirmar ventas pendientes.");
        if (!_detalles.Any())
            throw new InvalidOperationException("La venta no tiene productos.");

        var totalPagado = _pagos.Sum(p => p.Monto);
        if (!EsCredito && totalPagado < Total)
            throw new InvalidOperationException(
                $"Pago insuficiente. Pagado: S/{totalPagado:N2}. Total: S/{Total:N2}");

        Estado = EstadoVenta.Confirmada;
        MarcarModificado();
        AddDomainEvent(new VentaConfirmadaEvent(Id, SucursalId, Total, ClienteId));
    }

    public void MarcarComoCredito()
    {
        EsCredito = true;
        MarcarModificado();
    }

    public void Anular(string motivo)
    {
        if (Estado == EstadoVenta.Anulada)
            throw new InvalidOperationException("La venta ya está anulada.");
        Estado = EstadoVenta.Anulada;
        Observaciones = motivo;
        MarcarModificado();
        AddDomainEvent(new VentaAnuladaEvent(Id, motivo));
    }

    private void Recalcular()
    {
        Subtotal = _detalles.Sum(d => d.Subtotal);
        BaseImponible = Subtotal - DescuentoTotal;
        // En Perú el precio incluye IGV, lo desglosamos
        Igv = Math.Round(BaseImponible - BaseImponible / 1.18m, 2);
        Total = BaseImponible;
    }
}

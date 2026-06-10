using VentaRopa.Domain.Common;
using VentaRopa.Domain.Events;

namespace VentaRopa.Domain.Entities;

public class ProductoVariante : BaseEntity
{
    public Guid ProductoId { get; private set; }
    public Producto? Producto { get; private set; }
    public string Talla { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public string? CodigoBarras { get; private set; }
    public decimal PrecioVenta { get; private set; }
    public decimal CostoPromedio { get; private set; }
    public int Stock { get; private set; }
    public int StockMinimo { get; private set; }
    public string? FotoUrl { get; private set; }

    private ProductoVariante() { }

    internal static ProductoVariante Crear(Guid productoId, string talla, string color,
        decimal precioVenta, decimal costoInicial, int stockMinimo)
    {
        return new ProductoVariante
        {
            ProductoId = productoId,
            Talla = talla,
            Color = color,
            PrecioVenta = precioVenta,
            CostoPromedio = costoInicial,
            StockMinimo = stockMinimo
        };
    }

    public void AsignarCodigoBarras(string codigo) { CodigoBarras = codigo; MarcarModificado(); }
    public void ActualizarFoto(string url) { FotoUrl = url; MarcarModificado(); }
    public void ActualizarPrecio(decimal precio) { PrecioVenta = precio; MarcarModificado(); }

    // R26 — Costo promedio ponderado
    public void AgregarStock(int cantidad, decimal nuevoCosto)
    {
        if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");
        if (Stock + cantidad > 0)
            CostoPromedio = ((CostoPromedio * Stock) + (nuevoCosto * cantidad)) / (Stock + cantidad);
        Stock += cantidad;
        MarcarModificado();
    }

    // Retorna false si no hay stock suficiente
    public bool DescontarStock(int cantidad, Guid sucursalId)
    {
        if (Stock < cantidad) return false;
        Stock -= cantidad;
        MarcarModificado();

        if (BajoStockMinimo && Producto != null)
        {
            AddDomainEvent(new StockBajoMinimoEvent(
                Id, sucursalId, Producto.Nombre, Talla, Color, Stock, StockMinimo));
        }
        return true;
    }

    public bool BajoStockMinimo => Stock <= StockMinimo;

    public decimal MargenBruto => PrecioVenta > 0
        ? Math.Round((PrecioVenta - CostoPromedio) / PrecioVenta * 100, 2)
        : 0;
}

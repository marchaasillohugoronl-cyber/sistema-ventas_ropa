namespace VentaRopa.Domain.Events;

public record StockBajoMinimoEvent(
    Guid VarianteId,
    Guid SucursalId,
    string ProductoNombre,
    string Talla,
    string Color,
    int StockActual,
    int StockMinimo);

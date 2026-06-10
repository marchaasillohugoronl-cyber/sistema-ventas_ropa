namespace VentaRopa.Domain.Events;

public record VentaConfirmadaEvent(Guid VentaId, Guid SucursalId, decimal Total, Guid? ClienteId);

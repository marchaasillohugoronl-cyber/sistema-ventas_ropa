namespace VentaRopa.Domain.Events;

public record VentaAnuladaEvent(Guid VentaId, string Motivo);

namespace VentaRopa.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreadoEn { get; protected set; } = DateTime.UtcNow;
    public DateTime? ModificadoEn { get; protected set; }
    public bool Activo { get; protected set; } = true;

    private readonly List<object> _domainEvents = [];
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(object domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void MarcarModificado() => ModificadoEn = DateTime.UtcNow;
    public void Desactivar() { Activo = false; MarcarModificado(); }
}

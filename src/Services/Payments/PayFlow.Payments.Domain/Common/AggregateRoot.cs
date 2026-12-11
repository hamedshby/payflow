namespace PayFlow.Payments.Domain.Common;

/// <summary>
/// Base class for aggregate roots: the consistency boundary of the domain.
/// Collects domain events that are later persisted to the outbox.
/// </summary>
public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}

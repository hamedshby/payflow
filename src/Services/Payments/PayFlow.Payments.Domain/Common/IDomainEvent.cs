namespace PayFlow.Payments.Domain.Common;

/// <summary>
/// Marker for something meaningful that happened in the domain.
/// Every event records when it occurred.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}

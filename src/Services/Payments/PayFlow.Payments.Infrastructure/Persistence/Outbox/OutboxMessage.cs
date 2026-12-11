using System.Text.Json;
using System.Text.Json.Serialization;
using PayFlow.Payments.Domain.Common;

namespace PayFlow.Payments.Infrastructure.Persistence.Outbox;

/// <summary>
/// A domain event stored in the same transaction as the aggregate that raised it
/// (Transactional Outbox pattern). A background publisher later sends it to the broker.
/// </summary>
public sealed class OutboxMessage
{
    public const int MaxTypeLength = 128;
    public const int MaxErrorLength = 2000;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private OutboxMessage() { } // Required by EF Core

    /// <summary>Sequential identity: preserves insert order and keeps the clustered index append-only.</summary>
    public long Id { get; private set; }

    /// <summary>Globally unique id sent with the message so consumers can de-duplicate.</summary>
    public Guid MessageId { get; private set; }

    public string Type { get; private set; } = null!;
    public string Payload { get; private set; } = null!;
    public DateTimeOffset OccurredAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }
    public int Attempts { get; private set; }
    public string? LastError { get; private set; }

    public static OutboxMessage From(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        // Serialize using the runtime type; serializing as IDomainEvent
        // would only write the interface members (OccurredAt).
        var eventType = domainEvent.GetType();

        return new OutboxMessage
        {
            MessageId = Guid.CreateVersion7(domainEvent.OccurredAt),
            Type = eventType.Name,
            Payload = JsonSerializer.Serialize(domainEvent, eventType, SerializerOptions),
            OccurredAt = domainEvent.OccurredAt,
        };
    }

    public void MarkAsProcessed(DateTimeOffset now)
    {
        Attempts++;
        ProcessedAt = now;
        LastError = null;
    }

    public void RecordFailure(string error)
    {
        ArgumentNullException.ThrowIfNull(error);

        Attempts++;
        LastError = error.Length > MaxErrorLength ? error[..MaxErrorLength] : error;
    }
}

using PayFlow.Payments.Domain.Common;

namespace PayFlow.Payments.Domain.Payments;

/// <summary>
/// Raised when a new payment is created (status: Pending).
/// </summary>
public sealed record PaymentCreated(
    Guid PaymentId,
    string MerchantId,
    string OrderId,
    decimal Amount,
    DateTimeOffset OccurredAt) : IDomainEvent;

/// <summary>
/// Raised on every status transition (e.g. Pending → Authorized).
/// </summary>
public sealed record PaymentStatusChanged(
    Guid PaymentId,
    PaymentStatus From,
    PaymentStatus To,
    string? Reason,
    DateTimeOffset OccurredAt) : IDomainEvent;

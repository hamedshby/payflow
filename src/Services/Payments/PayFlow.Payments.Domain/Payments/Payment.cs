using PayFlow.Payments.Domain.Common;

namespace PayFlow.Payments.Domain.Payments;

/// <summary>
/// Payment aggregate root. All status changes go through the methods below,
/// which enforce the lifecycle described in <see cref="PaymentStatus"/>.
/// </summary>
public sealed class Payment : AggregateRoot
{
    public const int MaxReferenceLength = 64;
    public const int MaxFailureReasonLength = 256;

    // Explicit state machine: anything not listed here is an illegal transition.
    private static readonly Dictionary<PaymentStatus, PaymentStatus[]> AllowedTransitions = new()
    {
        [PaymentStatus.Pending] = [PaymentStatus.Authorized, PaymentStatus.Failed, PaymentStatus.Cancelled],
        [PaymentStatus.Authorized] = [PaymentStatus.Captured, PaymentStatus.Cancelled],
        [PaymentStatus.Captured] = [],
        [PaymentStatus.Failed] = [],
        [PaymentStatus.Cancelled] = [],
    };

    private Payment() { } // Required by EF Core

    public Guid Id { get; private set; }
    public string MerchantId { get; private set; } = null!;
    public string OrderId { get; private set; } = null!;
    public Money Amount { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Optimistic concurrency token, managed by SQL Server.</summary>
    public byte[] RowVersion { get; private set; } = [];

    public bool IsFinal => AllowedTransitions[Status].Length == 0;

    public static Payment Create(string merchantId, string orderId, Money amount, DateTimeOffset now)
    {
        EnsureValidReference(merchantId, nameof(merchantId), PaymentErrors.InvalidMerchant);
        EnsureValidReference(orderId, nameof(orderId), PaymentErrors.InvalidOrder);
        ArgumentNullException.ThrowIfNull(amount);

        var payment = new Payment
        {
            Id = Guid.CreateVersion7(now),
            MerchantId = merchantId,
            OrderId = orderId,
            Amount = amount,
            Status = PaymentStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now,
        };

        payment.Raise(new PaymentCreated(
            payment.Id, merchantId, orderId, amount.Amount, now));

        return payment;
    }

    public void Authorize(DateTimeOffset now) => TransitionTo(PaymentStatus.Authorized, now);

    public void Capture(DateTimeOffset now) => TransitionTo(PaymentStatus.Captured, now);

    public void Cancel(DateTimeOffset now) => TransitionTo(PaymentStatus.Cancelled, now);

    public void Fail(string reason, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > MaxFailureReasonLength)
        {
            throw new DomainException(
                PaymentErrors.InvalidFailureReason,
                $"Failure reason is required and must be at most {MaxFailureReasonLength} characters.");
        }

        TransitionTo(PaymentStatus.Failed, now, reason);
    }

    private void TransitionTo(PaymentStatus target, DateTimeOffset now, string? reason = null)
    {
        if (!AllowedTransitions[Status].Contains(target))
        {
            throw new DomainException(
                PaymentErrors.InvalidStatusTransition,
                $"Cannot change payment status from {Status} to {target}.");
        }

        var previous = Status;
        Status = target;
        FailureReason = reason;
        UpdatedAt = now;

        Raise(new PaymentStatusChanged(Id, previous, target, reason, now));
    }

    private static void EnsureValidReference(string value, string name, string errorCode)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > MaxReferenceLength)
        {
            throw new DomainException(
                errorCode,
                $"{name} is required and must be at most {MaxReferenceLength} characters.");
        }
    }
}

namespace PayFlow.Payments.Domain.Payments;

/// <summary>
/// Stable error codes for payment business rules.
/// These are part of the public API contract: never rename an existing code.
/// </summary>
public static class PaymentErrors
{
    public const string InvalidAmount = "payment.invalid_amount";
    public const string InvalidMerchant = "payment.invalid_merchant";
    public const string InvalidOrder = "payment.invalid_order";
    public const string InvalidFailureReason = "payment.invalid_failure_reason";
    public const string InvalidStatusTransition = "payment.invalid_status_transition";
}

namespace PayFlow.Payments.Domain.Payments;

/// <summary>
/// Lifecycle of a payment.
///
///   Pending ──► Authorized ──► Captured
///     │             │
///     ├──► Failed   └──► Cancelled
///     └──► Cancelled
///
/// Captured, Failed and Cancelled are final states.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Created, waiting for the bank/issuer response.</summary>
    Pending = 0,

    /// <summary>Funds are reserved on the customer's card but not yet transferred.</summary>
    Authorized = 1,

    /// <summary>Funds are transferred to the merchant. Final.</summary>
    Captured = 2,

    /// <summary>Rejected by the bank or a business rule. Final.</summary>
    Failed = 3,

    /// <summary>Cancelled before capture; reserved funds are released. Final.</summary>
    Cancelled = 4,
}

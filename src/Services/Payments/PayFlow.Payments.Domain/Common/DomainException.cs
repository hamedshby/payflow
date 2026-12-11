namespace PayFlow.Payments.Domain.Common;

/// <summary>
/// Thrown when a business rule is violated.
/// The API layer maps it to HTTP 422 (Unprocessable Entity).
/// </summary>
public sealed class DomainException(string code, string message) : Exception(message)
{
    /// <summary>
    /// Stable, machine-readable error code (e.g. "payment.invalid_amount").
    /// Clients should rely on this instead of the human-readable message.
    /// </summary>
    public string Code { get; } = code;
}

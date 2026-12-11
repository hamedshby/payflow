namespace PayFlow.Payments.Infrastructure.Persistence.Idempotency;

/// <summary>
/// Stores the outcome of a request made with an Idempotency-Key, so retries
/// with the same key replay the original response instead of repeating the operation.
/// Saved in the same transaction as the operation itself.
/// </summary>
public sealed class IdempotencyRecord
{
    public const int MaxKeyLength = 64;
    public const int RequestHashLength = 64; // SHA-256 as hex
    public const int MaxLocationLength = 256;

    private IdempotencyRecord() { } // Required by EF Core

    /// <summary>Keys are scoped per merchant: two merchants may use the same key.</summary>
    public string MerchantId { get; private set; } = null!;

    public string Key { get; private set; } = null!;

    /// <summary>Fingerprint of the request body, used to detect key reuse with a different payload.</summary>
    public string RequestHash { get; private set; } = null!;

    public int StatusCode { get; private set; }
    public string ResponseBody { get; private set; } = null!;
    public string? Location { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static IdempotencyRecord Create(
        string merchantId,
        string key,
        string requestHash,
        int statusCode,
        string responseBody,
        string? location,
        DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(merchantId);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(key.Length, MaxKeyLength, nameof(key));
        ArgumentException.ThrowIfNullOrWhiteSpace(requestHash);
        ArgumentOutOfRangeException.ThrowIfNotEqual(requestHash.Length, RequestHashLength, nameof(requestHash));
        ArgumentNullException.ThrowIfNull(responseBody);

        return new IdempotencyRecord
        {
            MerchantId = merchantId,
            Key = key,
            RequestHash = requestHash,
            StatusCode = statusCode,
            ResponseBody = responseBody,
            Location = location,
            CreatedAt = now,
        };
    }

    public bool MatchesRequest(string requestHash) =>
        string.Equals(RequestHash, requestHash, StringComparison.OrdinalIgnoreCase);
}

using PayFlow.Payments.Domain.Common;

namespace PayFlow.Payments.Domain.Payments;

/// <summary>
/// Immutable value object representing a monetary amount.
/// PayFlow is a single-currency system: all amounts are in USD.
/// An instance can only be created through <see cref="Of"/>, so it is always valid.
/// </summary>
public sealed record Money
{
    public const int MaxDecimalPlaces = 4;

    public decimal Amount { get; }

    // Parameter name must match the property name so EF Core can bind it.
    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Of(decimal amount)
    {
        if (amount <= 0)
        {
            throw new DomainException(
                PaymentErrors.InvalidAmount,
                "Amount must be greater than zero.");
        }

        if (decimal.Round(amount, MaxDecimalPlaces) != amount)
        {
            throw new DomainException(
                PaymentErrors.InvalidAmount,
                $"Amount supports at most {MaxDecimalPlaces} decimal places.");
        }

        return new Money(amount);
    }

    public override string ToString() => $"{Amount:0.00##}";
}

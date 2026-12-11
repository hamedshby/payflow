using PayFlow.Payments.Domain.Common;
using PayFlow.Payments.Domain.Payments;

namespace PayFlow.Payments.UnitTests.Payments;

public class MoneyTests
{
    public static TheoryData<decimal> NonPositiveAmounts => new() { 0m, -0.01m, -100m };

    [Theory]
    [MemberData(nameof(NonPositiveAmounts))]
    public void Of_rejects_non_positive_amounts(decimal amount)
    {
        var ex = Assert.Throws<DomainException>(() => Money.Of(amount));

        Assert.Equal(PaymentErrors.InvalidAmount, ex.Code);
    }

    [Theory]
    [InlineData(1.00001)]
    [InlineData(0.123456)]
    public void Of_rejects_more_than_four_decimal_places(decimal amount)
    {
        var ex = Assert.Throws<DomainException>(() => Money.Of(amount));

        Assert.Equal(PaymentErrors.InvalidAmount, ex.Code);
    }

    [Theory]
    [InlineData(0.0001)]
    [InlineData(1.5)]
    [InlineData(99.9999)]
    [InlineData(1_000_000)]
    public void Of_accepts_valid_amounts(decimal amount)
    {
        var money = Money.Of(amount);

        Assert.Equal(amount, money.Amount);
    }

    [Fact]
    public void Money_with_same_amount_are_equal()
    {
        Assert.Equal(Money.Of(10m), Money.Of(10.00m));
    }

    [Fact]
    public void ToString_uses_two_decimals_by_default()
    {
        Assert.Equal("25.50", Money.Of(25.5m).ToString());
    }
}

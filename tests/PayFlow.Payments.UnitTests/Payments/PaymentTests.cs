using PayFlow.Payments.Domain.Common;
using PayFlow.Payments.Domain.Payments;

namespace PayFlow.Payments.UnitTests.Payments;

public class PaymentTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private static Payment CreatePending() =>
        Payment.Create("merchant-1", "order-1", Money.Of(100m), Now);

    [Fact]
    public void Create_sets_pending_status_and_raises_PaymentCreated()
    {
        var payment = CreatePending();

        Assert.NotEqual(Guid.Empty, payment.Id);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(Now, payment.CreatedAt);
        Assert.Equal(Now, payment.UpdatedAt);
        Assert.False(payment.IsFinal);

        var created = Assert.IsType<PaymentCreated>(Assert.Single(payment.DomainEvents));
        Assert.Equal(payment.Id, created.PaymentId);
        Assert.Equal("merchant-1", created.MerchantId);
        Assert.Equal("order-1", created.OrderId);
        Assert.Equal(100m, created.Amount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_blank_merchant(string merchantId)
    {
        var ex = Assert.Throws<DomainException>(
            () => Payment.Create(merchantId, "order-1", Money.Of(1m), Now));

        Assert.Equal(PaymentErrors.InvalidMerchant, ex.Code);
    }

    [Fact]
    public void Create_rejects_too_long_order_id()
    {
        var orderId = new string('x', Payment.MaxReferenceLength + 1);

        var ex = Assert.Throws<DomainException>(
            () => Payment.Create("merchant-1", orderId, Money.Of(1m), Now));

        Assert.Equal(PaymentErrors.InvalidOrder, ex.Code);
    }

    [Fact]
    public void Authorize_then_capture_completes_the_payment()
    {
        var payment = CreatePending();

        payment.Authorize(Now.AddSeconds(1));
        payment.Capture(Now.AddSeconds(2));

        Assert.Equal(PaymentStatus.Captured, payment.Status);
        Assert.Equal(Now.AddSeconds(2), payment.UpdatedAt);
        Assert.True(payment.IsFinal);
        Assert.Equal(3, payment.DomainEvents.Count);

        var last = Assert.IsType<PaymentStatusChanged>(payment.DomainEvents.Last());
        Assert.Equal(PaymentStatus.Authorized, last.From);
        Assert.Equal(PaymentStatus.Captured, last.To);
    }

    [Fact]
    public void Capture_without_authorization_is_rejected()
    {
        var payment = CreatePending();

        var ex = Assert.Throws<DomainException>(() => payment.Capture(Now));

        Assert.Equal(PaymentErrors.InvalidStatusTransition, ex.Code);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Single(payment.DomainEvents);
    }

    [Fact]
    public void Fail_stores_reason_and_makes_payment_final()
    {
        var payment = CreatePending();

        payment.Fail("Insufficient funds", Now);

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Equal("Insufficient funds", payment.FailureReason);
        Assert.True(payment.IsFinal);
    }

    [Fact]
    public void Fail_requires_a_reason()
    {
        var payment = CreatePending();

        var ex = Assert.Throws<DomainException>(() => payment.Fail(" ", Now));

        Assert.Equal(PaymentErrors.InvalidFailureReason, ex.Code);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void Final_payment_cannot_change_status()
    {
        var payment = CreatePending();
        payment.Fail("Declined by issuer", Now);

        Assert.Throws<DomainException>(() => payment.Authorize(Now));
        Assert.Throws<DomainException>(() => payment.Cancel(Now));
    }

    [Fact]
    public void Authorized_payment_can_be_cancelled()
    {
        var payment = CreatePending();
        payment.Authorize(Now);

        payment.Cancel(Now);

        Assert.Equal(PaymentStatus.Cancelled, payment.Status);
        Assert.Null(payment.FailureReason);
    }

    [Fact]
    public void ClearDomainEvents_removes_all_events()
    {
        var payment = CreatePending();
        payment.Authorize(Now);

        payment.ClearDomainEvents();

        Assert.Empty(payment.DomainEvents);
    }
}

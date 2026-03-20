using SessionPlane.Application.Abstractions;

namespace SessionPlane.Infrastructure.Payments;

public sealed class MockPaymentGateway : IPaymentGateway
{
    public Task<PaymentIntentResult> CreatePaymentIntentAsync(long amountCents, string currency, string description, CancellationToken cancellationToken = default)
    {
        var id = "pi_mock_" + Guid.NewGuid().ToString("N")[..12];
        return Task.FromResult(new PaymentIntentResult(id, "requires_confirmation", amountCents, currency.ToLowerInvariant(), "Mock", id + "_secret"));
    }

    public Task<PaymentIntentResult> ConfirmTestPaymentAsync(string paymentId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PaymentIntentResult(paymentId, "succeeded", 0, "usd", "Mock", paymentId + "_secret"));
    }
}

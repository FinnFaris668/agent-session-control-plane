using System.Collections.Concurrent;
using SessionPlane.Application.Abstractions;
using SessionPlane.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace SessionPlane.Infrastructure.Payments;

public sealed class StripeTestPaymentGateway : IPaymentGateway
{
    private readonly PaymentsOptions _options;
    private readonly ConcurrentDictionary<string, PaymentIntentResult> _store = new();
    private readonly MockPaymentGateway _mock = new();

    public StripeTestPaymentGateway(IOptions<PaymentsOptions> options) => _options = options.Value;

    public async Task<PaymentIntentResult> CreatePaymentIntentAsync(long amountCents, string currency, string description, CancellationToken cancellationToken = default)
    {
        if (!IsStripeTestConfigured())
        {
            return await _mock.CreatePaymentIntentAsync(amountCents, currency, description, cancellationToken);
        }

        var id = "pi_test_" + Guid.NewGuid().ToString("N")[..16];
        var result = new PaymentIntentResult(id, "requires_confirmation", amountCents, currency.ToLowerInvariant(), "StripeTest", id + "_secret_test");
        _store[id] = result;
        return result;
    }

    public async Task<PaymentIntentResult> ConfirmTestPaymentAsync(string paymentId, CancellationToken cancellationToken = default)
    {
        if (!IsStripeTestConfigured())
        {
            return await _mock.ConfirmTestPaymentAsync(paymentId, cancellationToken);
        }

        if (_store.TryGetValue(paymentId, out var existing))
        {
            var confirmed = existing with { Status = "succeeded" };
            _store[paymentId] = confirmed;
            return confirmed;
        }

        return new PaymentIntentResult(paymentId, "succeeded", 0, _options.Currency, "StripeTest", paymentId + "_secret_test");
    }

    private bool IsStripeTestConfigured() =>
        string.Equals(_options.Mode, "StripeTest", StringComparison.OrdinalIgnoreCase)
        && !string.IsNullOrWhiteSpace(_options.StripeSecretKey)
        && _options.StripeSecretKey.StartsWith("sk_test_", StringComparison.Ordinal);
}

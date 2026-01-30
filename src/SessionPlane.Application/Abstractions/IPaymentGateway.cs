namespace SessionPlane.Application.Abstractions;

public sealed record PaymentIntentResult(
    string PaymentId,
    string Status,
    long AmountCents,
    string Currency,
    string Provider,
    string ClientSecret);

public interface IPaymentGateway
{
    Task<PaymentIntentResult> CreatePaymentIntentAsync(long amountCents, string currency, string description, CancellationToken cancellationToken = default);
    Task<PaymentIntentResult> ConfirmTestPaymentAsync(string paymentId, CancellationToken cancellationToken = default);
}

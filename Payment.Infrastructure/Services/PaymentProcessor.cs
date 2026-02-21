using Payment.Domain.Entities;
using Payment.Application.Common.Interfaces;

namespace Payment.Infrastructure.Services;
public class PaymentProcessor : IPaymentProcessor
{
    private static readonly Random _random = new();

    public async Task<(bool Success, string? FailureReason)> ProcessAsync(
        PaymentTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        // Simulate network latency
        await Task.Delay(TimeSpan.FromMilliseconds(200), cancellationToken);

        // Simulate ~10% rejection rate
        if (_random.Next(1, 11) == 1)
            return (false, "Payment gateway declined: insufficient funds simulation.");

        // Simulate rejection for amounts over 500,000
        if (transaction.Amount > 500_000)
            return (false, "Payment gateway rejected: amount exceeds processing limit.");

        return (true, null);
    }
}

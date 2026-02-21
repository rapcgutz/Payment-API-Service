using Payment.Domain.Entities;

namespace Payment.Application.Common.Interfaces;

/// <summary>
/// Abstraction for simulated payment processing.
/// </summary>
public interface IPaymentProcessor
{
    Task<(bool Success, string? FailureReason)> ProcessAsync(
        PaymentTransaction transaction,
        CancellationToken cancellationToken = default);
}

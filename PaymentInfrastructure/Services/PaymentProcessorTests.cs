using FluentAssertions;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Services;

namespace Payment.Infrastructure.Tests.Services;

public class PaymentProcessorTests
{
    [Fact]
    public async Task ProcessAsync_NormalAmount_ShouldReturnResult()
    {
        // Arrange
        var processor = new PaymentProcessor();
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");

        // Act
        var (success, failureReason) = await processor.ProcessAsync(transaction);

        // Assert — either success or simulated failure, both are valid
        if (success)
            failureReason.Should().BeNull();
        else
            failureReason.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ProcessAsync_AmountExceedsLimit_ShouldAlwaysReturnFailed()
    {
        // Arrange
        var processor = new PaymentProcessor();
        var transaction = PaymentTransaction.Create("ref-002", 600_000m, Currency.USD, "client-1");

        // Act
        var (success, failureReason) = await processor.ProcessAsync(transaction);

        // Assert
        success.Should().BeFalse();
        failureReason.Should().Contain("exceeds processing limit");
    }
}
using FluentAssertions;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Domain.Tests.Entities;

public class PaymentTransactionTests
{
    // Create
    [Fact]
    public void Create_ValidArguments_ShouldSetPropertiesCorrectly()
    {
        // Act
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");

        // Assert
        transaction.ReferenceId.Should().Be("ref-001");
        transaction.Amount.Should().Be(100m);
        transaction.Currency.Should().Be(Currency.USD);
        transaction.CreatedBy.Should().Be("client-1");
        transaction.Status.Should().Be(PaymentStatus.Pending);
        transaction.FailureReason.Should().BeNull();
        transaction.Id.Should().NotBeEmpty();
        transaction.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
        transaction.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldGenerateUniqueIds()
    {
        // Act
        var t1 = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");
        var t2 = PaymentTransaction.Create("ref-002", 100m, Currency.USD, "client-1");

        // Assert
        t1.Id.Should().NotBe(t2.Id);
    }

    // Status Transitions

    [Fact]
    public void MarkAsProcessing_ShouldUpdateStatusAndUpdatedAt()
    {
        // Arrange
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");

        // Act
        transaction.MarkAsProcessing();

        // Assert
        transaction.Status.Should().Be(PaymentStatus.Processing);
        transaction.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void MarkAsCompleted_ShouldUpdateStatus()
    {
        // Arrange
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");
        transaction.MarkAsProcessing();

        // Act
        transaction.MarkAsCompleted();

        // Assert
        transaction.Status.Should().Be(PaymentStatus.Completed);
        transaction.FailureReason.Should().BeNull();
    }

    [Fact]
    public void MarkAsFailed_ShouldUpdateStatusAndSetFailureReason()
    {
        // Arrange
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");
        transaction.MarkAsProcessing();

        // Act
        transaction.MarkAsFailed("Insufficient funds.");

        // Assert
        transaction.Status.Should().Be(PaymentStatus.Failed);
        transaction.FailureReason.Should().Be("Insufficient funds.");
    }

    [Fact]
    public void MarkAsRejected_ShouldUpdateStatusAndSetFailureReason()
    {
        // Arrange
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");

        // Act
        transaction.MarkAsRejected("Amount exceeds processing limit.");

        // Assert
        transaction.Status.Should().Be(PaymentStatus.Rejected);
        transaction.FailureReason.Should().Be("Amount exceeds processing limit.");
    }

    // State Checks
    [Fact]
    public void NewTransaction_ShouldAlwaysStartAsPending()
    {
        // Act
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.PHP, "client-1");

        // Assert
        transaction.Status.Should().Be(PaymentStatus.Pending);
    }

    [Theory]
    [InlineData(Currency.USD)]
    [InlineData(Currency.EUR)]
    [InlineData(Currency.GBP)]
    [InlineData(Currency.PHP)]
    [InlineData(Currency.SGD)]
    [InlineData(Currency.AUD)]
    public void Create_AllSupportedCurrencies_ShouldSetCorrectly(Currency currency)
    {
        // Act
        var transaction = PaymentTransaction.Create("ref-001", 100m, currency, "client-1");

        // Assert
        transaction.Currency.Should().Be(currency);
    }
}
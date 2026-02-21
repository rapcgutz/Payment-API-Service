using FluentAssertions;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Repositories;
using PaymentInfrastructure.Tests.Common;

namespace Payment.Infrastructure.Tests.Repositories;

public class PaymentRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistTransaction()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");

        // Act
        await repo.AddAsync(transaction);

        // Assert
        var saved = await repo.GetByIdAsync(transaction.Id);
        saved.Should().NotBeNull();
        saved!.ReferenceId.Should().Be("ref-001");
    }

    [Fact]
    public async Task GetByIdAsync_NonExisting_ShouldReturnNull()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);

        // Act
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByReferenceIdAsync_ExistingReference_ShouldReturnTransaction()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);
        var transaction = PaymentTransaction.Create("ref-002", 200m, Currency.EUR, "client-1");
        await repo.AddAsync(transaction);

        // Act
        var result = await repo.GetByReferenceIdAsync("ref-002");

        // Assert
        result.Should().NotBeNull();
        result!.Amount.Should().Be(200m);
    }

    [Fact]
    public async Task GetByReferenceIdAsync_NonExisting_ShouldReturnNull()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);

        // Act
        var result = await repo.GetByReferenceIdAsync("non-existing-ref");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTransactions()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);
        await repo.AddAsync(PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1"));
        await repo.AddAsync(PaymentTransaction.Create("ref-002", 200m, Currency.EUR, "client-1"));
        await repo.AddAsync(PaymentTransaction.Create("ref-003", 300m, Currency.PHP, "client-1"));

        // Act
        var result = await repo.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistStatusChange()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new PaymentRepository(context);
        var transaction = PaymentTransaction.Create("ref-001", 100m, Currency.USD, "client-1");
        await repo.AddAsync(transaction);

        // Act
        transaction.MarkAsCompleted();
        await repo.UpdateAsync(transaction);

        // Assert
        var updated = await repo.GetByIdAsync(transaction.Id);
        updated!.Status.Should().Be(PaymentStatus.Completed);
    }
}
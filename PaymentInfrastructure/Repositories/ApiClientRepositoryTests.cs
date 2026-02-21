using FluentAssertions;
using Payment.Domain.Entities;
using Payment.Infrastructure.Repositories;
using PaymentInfrastructure.Tests.Common;

namespace Payment.Infrastructure.Tests.Repositories;

public class ApiClientRepositoryTests
{
    [Fact]
    public async Task GetByClientIdAsync_ExistingActiveClient_ShouldReturnClient()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var client = ApiClient.Create("client-001", "hashedsecret", "Test Client");
        context.ApiClients.Add(client);
        await context.SaveChangesAsync();

        var repo = new ApiClientRepository(context);

        // Act
        var result = await repo.GetByClientIdAsync("client-001");

        // Assert
        result.Should().NotBeNull();
        result!.ClientId.Should().Be("client-001");
    }

    [Fact]
    public async Task GetByClientIdAsync_NonExisting_ShouldReturnNull()
    {
        // Arrange
        using var context = InMemoryDbContextFactory.Create();
        var repo = new ApiClientRepository(context);

        // Act
        var result = await repo.GetByClientIdAsync("non-existing");

        // Assert
        result.Should().BeNull();
    }
}
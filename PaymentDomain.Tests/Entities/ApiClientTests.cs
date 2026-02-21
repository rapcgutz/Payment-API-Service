using FluentAssertions;
using Payment.Domain.Entities;

namespace Payment.Domain.Tests.Entities;

public class ApiClientTests
{
    [Fact]
    public void Create_ValidArguments_ShouldSetPropertiesCorrectly()
    {
        // Act
        var client = ApiClient.Create("client-001", "hashedsecret", "Test Client");

        // Assert
        client.ClientId.Should().Be("client-001");
        client.ClientSecretHash.Should().Be("hashedsecret");
        client.Name.Should().Be("Test Client");
        client.IsActive.Should().BeTrue();
        client.Id.Should().NotBeEmpty();
        client.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldDefaultToActive()
    {
        // Act
        var client = ApiClient.Create("client-001", "hashedsecret", "Test Client");

        // Assert
        client.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_ShouldGenerateUniqueIds()
    {
        // Act
        var c1 = ApiClient.Create("client-001", "hash1", "Client 1");
        var c2 = ApiClient.Create("client-002", "hash2", "Client 2");

        // Assert
        c1.Id.Should().NotBe(c2.Id);
    }
}
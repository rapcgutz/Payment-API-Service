using FluentAssertions;
using Payment.Infrastructure.Services;

namespace Payment.Infrastructure.Tests.Services;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ShouldReturnNonEmptyHash()
    {
        // Act
        var hash = _hasher.Hash("secret123");

        // Assert
        hash.Should().NotBeNullOrEmpty();
        hash.Should().NotBe("secret123");
    }

    [Fact]
    public void Hash_SamePlaintext_ShouldReturnDifferentHashes()
    {
        // BCrypt generates a new salt each time
        var hash1 = _hasher.Hash("secret123");
        var hash2 = _hasher.Hash("secret123");

        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void Verify_CorrectSecret_ShouldReturnTrue()
    {
        // Arrange
        var hash = _hasher.Hash("secret123");

        // Act
        var result = _hasher.Verify("secret123", hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Verify_WrongSecret_ShouldReturnFalse()
    {
        // Arrange
        var hash = _hasher.Hash("secret123");

        // Act
        var result = _hasher.Verify("wrongpassword", hash);

        // Assert
        result.Should().BeFalse();
    }
}
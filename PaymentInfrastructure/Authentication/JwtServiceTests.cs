using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Payment.Infrastructure.Authentication;

namespace Payment.Infrastructure.Tests.Authentication;

public class JwtServiceTests
{
    private readonly JwtService _jwtService;

    public JwtServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:Secret", "super-secret-key-for-testing-min-32-chars!" },
                { "Jwt:Issuer", "payment-api" },
                { "Jwt:Audience", "payment-clients" },
                { "Jwt:ExpiryMinutes", "60" }
            })
            .Build();

        _jwtService = new JwtService(config);
    }

    [Fact]
    public void GenerateToken_ShouldReturnNonEmptyToken()
    {
        // Act
        var token = _jwtService.GenerateToken("client-001", "Test Client");

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3); // JWT has 3 parts
    }

    [Fact]
    public void ValidateToken_ValidToken_ShouldReturnTrue()
    {
        // Arrange
        var token = _jwtService.GenerateToken("client-001", "Test Client");

        // Act
        var result = _jwtService.ValidateToken(token);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateToken_InvalidToken_ShouldReturnFalse()
    {
        // Act
        var result = _jwtService.ValidateToken("invalid.token.value");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateToken_TamperedToken_ShouldReturnFalse()
    {
        // Arrange
        var token = _jwtService.GenerateToken("client-001", "Test Client");
        var tampered = token[..^5] + "XXXXX"; // Modify signature

        // Act
        var result = _jwtService.ValidateToken(tampered);

        // Assert
        result.Should().BeFalse();
    }
}
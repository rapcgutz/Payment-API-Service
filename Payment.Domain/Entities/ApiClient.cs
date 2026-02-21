namespace Payment.Domain.Entities;

/// <summary>
/// Represents an authenticated API client (used for JWT generation).
/// </summary>
public class ApiClient
{
    public Guid Id { get; private set; }
    public string ClientId { get; private set; } = string.Empty;
    public string ClientSecretHash { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private ApiClient() { }

    public static ApiClient Create(string clientId, string clientSecretHash, string name)
    {
        return new ApiClient
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            ClientSecretHash = clientSecretHash,
            Name = name,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}

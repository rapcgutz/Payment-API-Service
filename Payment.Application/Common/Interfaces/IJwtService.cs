namespace Payment.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(string clientId, string clientName);
    bool ValidateToken(string token);
}

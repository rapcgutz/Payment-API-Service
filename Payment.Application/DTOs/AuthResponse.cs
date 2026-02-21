namespace Payment.Application.DTOs;

public record AuthResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn
);

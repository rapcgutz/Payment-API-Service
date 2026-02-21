using MediatR;
using Payment.Application.Common.Constants;
using Payment.Application.Common.Exceptions;
using Payment.Application.Common.Interfaces;
using Payment.Application.DTOs;

namespace Payment.Application.Commands.AuthenticateClient;

public class AuthenticateClientCommandHandler : IRequestHandler<AuthenticateClientCommand, AuthResponse>
{
    private readonly IApiClientRepository _clientRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthenticateClientCommandHandler(
        IApiClientRepository clientRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _clientRepository = clientRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> Handle(AuthenticateClientCommand request, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByClientIdAsync(request.ClientId, cancellationToken);

        // Use constant-time comparison to prevent timing attacks
        if (client is null || !_passwordHasher.Verify(request.ClientSecret, client.ClientSecretHash))
            throw ApiException.Unauthorized(ValidationMessages.Auth.InvalidCredentials);
        if (!client.IsActive)
            throw ApiException.Forbidden(ValidationMessages.Auth.ClientDeactivated);

        var token = _jwtService.GenerateToken(client.ClientId, client.Name);

        return new AuthResponse(
            AccessToken: token,
            TokenType: "Bearer",
            ExpiresIn: 3600
        );
    }
}

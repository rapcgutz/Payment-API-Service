using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Commands.AuthenticateClient;

public record AuthenticateClientCommand(
    string ClientId,
    string ClientSecret
) : IRequest<AuthResponse>;

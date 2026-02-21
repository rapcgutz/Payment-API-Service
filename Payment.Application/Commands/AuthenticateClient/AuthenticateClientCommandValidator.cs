using FluentValidation;
using Payment.Application.Common.Constants;

namespace Payment.Application.Commands.AuthenticateClient;

public class AuthenticateClientCommandValidator : AbstractValidator<AuthenticateClientCommand>
{
    public AuthenticateClientCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage(ValidationMessages.Auth.ClientIdRequired);

        RuleFor(x => x.ClientSecret)
            .NotEmpty().WithMessage(ValidationMessages.Auth.ClientSecretRequired);
    }
}
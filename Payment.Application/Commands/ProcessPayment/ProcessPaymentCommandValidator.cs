using FluentValidation;
using Payment.Application.Common.Constants;
using Payment.Domain.Enums;

namespace Payment.Application.Commands.ProcessPayment;

public class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
{
    private static readonly HashSet<string> SupportedCurrencies =
        new(Enum.GetNames<Currency>(), StringComparer.OrdinalIgnoreCase);

    public ProcessPaymentCommandValidator()
    {
        RuleFor(x => x.ReferenceId)
            .NotEmpty().WithMessage(ValidationMessages.Payment.ReferenceIdRequired)
            .MaximumLength(100).WithMessage(ValidationMessages.Payment.ReferenceIdMaxLength)
            .Matches(@"^[a-zA-Z0-9\-_]+$").WithMessage(ValidationMessages.Payment.ReferenceIdInvalidFormat);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage(ValidationMessages.Payment.AmountGreaterThanZero)
            .LessThanOrEqualTo(1_000_000).WithMessage(ValidationMessages.Payment.AmountMaxValue)
            .Must(a => decimal.Round(a, 2) == a).WithMessage(ValidationMessages.Payment.AmountDecimalPlaces);

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage(ValidationMessages.Payment.CurrencyRequired)
            .Must(c => SupportedCurrencies.Contains(c))
            .WithMessage(ValidationMessages.Payment.CurrencyInvalid);

        RuleFor(x => x.RequestedBy)
            .NotEmpty().WithMessage(ValidationMessages.Payment.RequestorRequired);
    }
}
using Payment.Domain.Enums;

namespace Payment.Application.Common.Constants;

public static class ValidationMessages
{
    public static class Payment
    {
        public const string ReferenceIdRequired = "ReferenceId (idempotency key) is required.";
        public const string ReferenceIdMaxLength = "ReferenceId must not exceed 100 characters.";
        public const string ReferenceIdInvalidFormat = "ReferenceId may only contain alphanumeric characters, hyphens, and underscores.";
        public const string AmountGreaterThanZero = "Amount must be greater than zero.";
        public const string AmountMaxValue = "Amount must not exceed 1,000,000.";
        public const string AmountDecimalPlaces = "Amount must not have more than 2 decimal places.";
        public const string CurrencyRequired = "Currency is required.";
        public static readonly string CurrencyInvalid = $"Currency must be one of: {string.Join(", ", Enum.GetNames<Currency>())}.";
        public const string RequestorRequired = "Requestor identity is required.";
    }

    public static class Auth
    {
        public const string ClientIdRequired = "ClientId is required.";
        public const string ClientSecretRequired = "ClientSecret is required.";
        public const string InvalidCredentials = "Invalid client credentials.";
        public const string ClientDeactivated = "This API client has been deactivated.";
    }

    public static class Errors
    {
        public const string JwtSecretNotConfigured = "JWT Secret is not configured.";
        public const string CurrencyNotSupported = "Currency '{0}' is not supported.";
        public const string PaymentNotFound = "Payment";
        public const string UnexpectedError = "An unexpected error occurred.";
        public const string ValidationError = "One or more validation errors occurred.";
    }
}
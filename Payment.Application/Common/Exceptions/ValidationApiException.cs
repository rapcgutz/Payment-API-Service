using Payment.Application.Common.Constants;
using System.Net;

namespace Payment.Application.Common.Exceptions;

public class ValidationApiException : ApiException
{
    public IEnumerable<string> ValidationErrors { get; }

    public ValidationApiException(IEnumerable<string> errors)
        : base(HttpStatusCode.UnprocessableEntity, "VALIDATION_ERROR", ValidationMessages.Errors.ValidationError)
    {
        ValidationErrors = errors;
    }
}

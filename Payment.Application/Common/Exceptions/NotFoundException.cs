using System.Net;

namespace Payment.Application.Common.Exceptions;

public class NotFoundException : ApiException
{
    public NotFoundException(string resource, object key)
        : base(HttpStatusCode.NotFound, "NOT_FOUND", $"{resource} with key '{key}' was not found.")
    { }
}

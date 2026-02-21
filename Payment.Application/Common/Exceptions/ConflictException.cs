using System.Net;

namespace Payment.Application.Common.Exceptions;

public class ConflictException : ApiException
{
    public ConflictException(string message)
        : base(HttpStatusCode.Conflict, "CONFLICT", message)
    { }
}

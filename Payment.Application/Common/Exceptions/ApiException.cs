using System.Net;

namespace Payment.Application.Common.Exceptions;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string ErrorCode { get; }

    public ApiException(HttpStatusCode statusCode, string errorCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    // Factory helpers for common cases
    public static ApiException NotFound(string resource, string identifier) =>
        new(HttpStatusCode.NotFound, "NOT_FOUND", $"{resource} '{identifier}' was not found.");

    public static ApiException Conflict(string message) =>
        new(HttpStatusCode.Conflict, "CONFLICT", message);

    public static ApiException BadRequest(string message) =>
        new(HttpStatusCode.BadRequest, "BAD_REQUEST", message);

    public static ApiException Unauthorized(string message = "Unauthorized access.") =>
        new(HttpStatusCode.Unauthorized, "UNAUTHORIZED", message);

    public static ApiException Forbidden(string message = "Access denied.") =>
        new(HttpStatusCode.Forbidden, "FORBIDDEN", message);

    public static ApiException UnprocessableEntity(string message) =>
        new(HttpStatusCode.UnprocessableEntity, "UNPROCESSABLE_ENTITY", message);
}

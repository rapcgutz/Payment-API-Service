using Payment.Application.Common.Constants;
using Payment.Application.Common.Exceptions;
using Payment.Application.DTOs;
using System.Net;
using System.Text.Json;

namespace Payment.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationApiException ex)
        {
            _logger.LogWarning("Validation failed: {Errors}", string.Join("; ", ex.ValidationErrors));
            await WriteResponseAsync(context, (int)ex.StatusCode,
                ApiResponse<object>.Fail(ex.ErrorCode, ex.Message, ex.ValidationErrors));
        }
        catch (ApiException ex)
        {
            _logger.LogWarning("ApiException [{ErrorCode}]: {Message}", ex.ErrorCode, ex.Message);
            await WriteResponseAsync(context, (int)ex.StatusCode,
                ApiResponse<object>.Fail(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteResponseAsync(context, (int)HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail("INTERNAL_ERROR", ValidationMessages.Errors.UnexpectedError));
        }
    }

    private static async Task WriteResponseAsync<T>(HttpContext context, int statusCode, ApiResponse<T> response)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}

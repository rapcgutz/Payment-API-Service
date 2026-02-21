namespace Payment.Application.DTOs;

public record PaymentResponse(
    Guid Id,
    string ReferenceId,
    decimal Amount,
    string Currency,
    string Status,
    string? FailureReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

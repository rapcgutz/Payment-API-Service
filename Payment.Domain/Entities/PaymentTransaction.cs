using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class PaymentTransaction
{
    public Guid Id { get; private set; }
    public string ReferenceId { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public Currency Currency { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? FailureReason { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    private PaymentTransaction() { }

    public static PaymentTransaction Create(
        string referenceId,
        decimal amount,
        Currency currency,
        string createdBy)
    {
        return new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            ReferenceId = referenceId,
            Amount = amount,
            Currency = currency,
            Status = PaymentStatus.Pending,
            CreatedBy = createdBy,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }

    public void MarkAsProcessing()
    {
        Status = PaymentStatus.Processing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Status = PaymentStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsFailed(string reason)
    {
        Status = PaymentStatus.Failed;
        FailureReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsRejected(string reason)
    {
        Status = PaymentStatus.Rejected;
        FailureReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

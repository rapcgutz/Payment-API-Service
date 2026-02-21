using MediatR;
using Payment.Application.Common.Constants;
using Payment.Application.Common.Exceptions;
using Payment.Application.Common.Interfaces;
using Payment.Application.DTOs;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.Commands.ProcessPayment;

public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, PaymentResponse>
{
    private readonly IPaymentRepository _repository;
    private readonly IPaymentProcessor _processor;

    public ProcessPaymentCommandHandler(
        IPaymentRepository repository,
        IPaymentProcessor processor)
    {
        _repository = repository;
        _processor = processor;
    }

    public async Task<PaymentResponse> Handle(
        ProcessPaymentCommand request,
        CancellationToken cancellationToken)
    {
        // Idempotency check — return existing result if same ReferenceId
        var existing = await _repository.GetByReferenceIdAsync(request.ReferenceId, cancellationToken);
        if (existing is not null)
        {
            // If still processing, return in-progress state
            if (existing.Status == PaymentStatus.Processing || existing.Status == PaymentStatus.Pending)
                return MapToResponse(existing);

            // If already completed or failed, return the existing result (idempotent)
            return MapToResponse(existing);
        }

        // Parse currency
        if (!Enum.TryParse<Currency>(request.Currency, ignoreCase: true, out var currency))
            throw ApiException.BadRequest(
                string.Format(ValidationMessages.Errors.CurrencyNotSupported, request.Currency));

        // Create transaction
        var transaction = PaymentTransaction.Create(
            request.ReferenceId,
            request.Amount,
            currency,
            request.RequestedBy);

        await _repository.AddAsync(transaction, cancellationToken);

        // Move to processing
        transaction.MarkAsProcessing();
        await _repository.UpdateAsync(transaction, cancellationToken);

        // Simulate payment processor
        var (success, failureReason) = await _processor.ProcessAsync(transaction, cancellationToken);

        if (success)
            transaction.MarkAsCompleted();
        else
            transaction.MarkAsFailed(failureReason ?? "Payment processor declined the transaction.");

        await _repository.UpdateAsync(transaction, cancellationToken);

        return MapToResponse(transaction);
    }

    private static PaymentResponse MapToResponse(PaymentTransaction t) =>
        new(t.Id, t.ReferenceId, t.Amount, t.Currency.ToString(),
            t.Status.ToString(), t.FailureReason, t.CreatedAt, t.UpdatedAt);
}

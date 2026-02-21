using MediatR;
using Payment.Application.Common.Constants;
using Payment.Application.Common.Exceptions;
using Payment.Application.Common.Interfaces;
using Payment.Application.DTOs;

namespace Payment.Application.Queries.GetPayment;

public class GetPaymentQueryHandler : IRequestHandler<GetPaymentQuery, PaymentResponse>
{
    private readonly IPaymentRepository _repository;

    public GetPaymentQueryHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentResponse> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw ApiException.NotFound(ValidationMessages.Errors.PaymentNotFound, request.Id.ToString());

        return new PaymentResponse(
            transaction.Id,
            transaction.ReferenceId,
            transaction.Amount,
            transaction.Currency.ToString(),
            transaction.Status.ToString(),
            transaction.FailureReason,
            transaction.CreatedAt,
            transaction.UpdatedAt
        );
    }
}

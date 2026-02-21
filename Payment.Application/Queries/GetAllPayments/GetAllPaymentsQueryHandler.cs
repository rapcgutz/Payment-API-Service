using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Common.Interfaces;

namespace Payment.Application.Queries.GetAllPayments;

public class GetAllPaymentsQueryHandler : IRequestHandler<GetAllPaymentsQuery, IEnumerable<PaymentResponse>>
{
    private readonly IPaymentRepository _repository;

    public GetAllPaymentsQueryHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PaymentResponse>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
    {
        var transactions = await _repository.GetAllAsync(cancellationToken);

        return transactions.Select(t => new PaymentResponse(
            t.Id,
            t.ReferenceId,
            t.Amount,
            t.Currency.ToString(),
            t.Status.ToString(),
            t.FailureReason,
            t.CreatedAt,
            t.UpdatedAt
        ));
    }
}

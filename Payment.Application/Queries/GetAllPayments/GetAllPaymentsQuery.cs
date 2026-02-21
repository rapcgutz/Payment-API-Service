using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Queries.GetAllPayments;

public record GetAllPaymentsQuery() : IRequest<IEnumerable<PaymentResponse>>;

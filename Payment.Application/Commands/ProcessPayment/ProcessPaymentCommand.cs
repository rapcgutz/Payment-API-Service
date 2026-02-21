using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Commands.ProcessPayment;

public record ProcessPaymentCommand(
    string ReferenceId,
    decimal Amount,
    string Currency,
    string RequestedBy  // from JWT subject claim
) : IRequest<PaymentResponse>;

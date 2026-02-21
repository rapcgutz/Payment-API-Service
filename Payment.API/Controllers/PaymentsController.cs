using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Commands.ProcessPayment;
using Payment.Application.DTOs;
using Payment.Application.Queries.GetAllPayments;
using Payment.Application.Queries.GetPayment;
using System.Security.Claims;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Process a new payment.
    // Idempotent: same ReferenceId returns same result.
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ProcessPayment(
        [FromBody] ProcessPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? "unknown";

        var command = new ProcessPaymentCommand(
            request.ReferenceId,
            request.Amount,
            request.Currency,
            clientId);

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<PaymentResponse>.Ok(result, "Payment processed."));
    }

    // Get a specific payment by ID.
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayment(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPaymentQuery(id), cancellationToken);
        return Ok(ApiResponse<PaymentResponse>.Ok(result));
    }

    // Get all payments
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<PaymentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPayments(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllPaymentsQuery(), cancellationToken);
        return Ok(ApiResponse<IEnumerable<PaymentResponse>>.Ok(result));
    }
}

public record ProcessPaymentRequest(
    string ReferenceId,
    decimal Amount,
    string Currency
);

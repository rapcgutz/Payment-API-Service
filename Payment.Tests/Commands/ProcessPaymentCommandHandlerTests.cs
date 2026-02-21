using FluentAssertions;
using Moq;
using Payment.Application.Commands.ProcessPayment;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace PaymentApplication.Tests.Commands;

public class ProcessPaymentCommandHandlerTests
{
    private readonly Mock<IPaymentRepository> _repositoryMock;
    private readonly Mock<IPaymentProcessor> _processorMock;
    private readonly ProcessPaymentCommandHandler _handler;

    public ProcessPaymentCommandHandlerTests()
    {
        _repositoryMock = new Mock<IPaymentRepository>();
        _processorMock = new Mock<IPaymentProcessor>();
        _handler = new ProcessPaymentCommandHandler(_repositoryMock.Object, _processorMock.Object);
    }

    //Validate the request
    [Fact]
    public async Task Handle_ValidRequest_ShouldCreateAndProcessPayment()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-001", 100.00m, "USD", "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync((PaymentTransaction?)null);

        _processorMock
            .Setup(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert
        result.Should().NotBeNull();
        result.ReferenceId.Should().Be("ref-001");
        result.Status.Should().Be("Completed");
        result.FailureReason.Should().BeNull();
    }

    [Fact]
    public async Task Handle_InvalidCurrency_ShouldThrowApiException()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-002", 100.00m, "INVALID", "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync((PaymentTransaction?)null);

        // Act
        var act = async () => await _handler.Handle(command, default);

        // Assert
        await act.Should().ThrowAsync<Payment.Application.Common.Exceptions.ApiException>()
            .WithMessage("*INVALID*");
    }

    //Prevent duplicate charges
    [Fact]
    public async Task Handle_DuplicateReferenceId_ShouldReturnExistingTransaction()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-001", 100.00m, "USD", "test-client");

        var existing = PaymentTransaction.Create("ref-001", 100.00m, Currency.USD, "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync(existing);

        // Act
        var result = await _handler.Handle(command, default);

        // Assert
        result.ReferenceId.Should().Be("ref-001");

        // Processor should NEVER be called for duplicates
        _processorMock.Verify(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default), Times.Never);

        // Repository AddAsync should NEVER be called for duplicates
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<PaymentTransaction>(), default), Times.Never);
    }

    [Fact]
    public async Task Handle_DuplicateReferenceId_WhenStillProcessing_ShouldReturnInProgressState()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-001", 100.00m, "USD", "test-client");

        var existing = PaymentTransaction.Create("ref-001", 100.00m, Currency.USD, "test-client");
        existing.MarkAsProcessing();

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync(existing);

        // Act
        var result = await _handler.Handle(command, default);

        // Assert
        result.Status.Should().Be("Processing");
        _processorMock.Verify(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default), Times.Never);
    }

    //Simulate payment processing

    [Fact]
    public async Task Handle_ProcessorSucceeds_ShouldReturnSuccessResponse()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-003", 500.00m, "PHP", "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync((PaymentTransaction?)null);

        _processorMock
            .Setup(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert — Success response
        result.Status.Should().Be("Completed");
        result.FailureReason.Should().BeNull();
        result.Amount.Should().Be(500.00m);
        result.Currency.Should().Be("PHP");
    }

    [Fact]
    public async Task Handle_ProcessorFails_ShouldReturnErrorResponse()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-004", 100.00m, "USD", "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync((PaymentTransaction?)null);

        _processorMock
            .Setup(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default))
            .ReturnsAsync((false, "Payment gateway declined: insufficient funds simulation."));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert — Error response
        result.Status.Should().Be("Failed");
        result.FailureReason.Should().Be("Payment gateway declined: insufficient funds simulation.");
    }

    [Fact]
    public async Task Handle_AmountExceedsLimit_ShouldReturnRejectedState()
    {
        // Arrange
        var command = new ProcessPaymentCommand("ref-005", 600_000.00m, "USD", "test-client");

        _repositoryMock
            .Setup(r => r.GetByReferenceIdAsync(command.ReferenceId, default))
            .ReturnsAsync((PaymentTransaction?)null);

        _processorMock
            .Setup(p => p.ProcessAsync(It.IsAny<PaymentTransaction>(), default))
            .ReturnsAsync((false, "Payment gateway rejected: amount exceeds processing limit."));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert — Rejected state
        result.Status.Should().Be("Failed");
        result.FailureReason.Should().Contain("exceeds processing limit");
    }
}
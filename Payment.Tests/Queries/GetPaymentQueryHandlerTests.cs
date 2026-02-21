using FluentAssertions;
using Moq;
using Payment.Application.Common.Exceptions;
using Payment.Application.Common.Interfaces;
using Payment.Application.Queries.GetPayment;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace PaymentApplication.Tests.Queries;

public class GetPaymentQueryHandlerTests
{
    private readonly Mock<IPaymentRepository> _repositoryMock;
    private readonly GetPaymentQueryHandler _handler;

    public GetPaymentQueryHandlerTests()
    {
        _repositoryMock = new Mock<IPaymentRepository>();
        _handler = new GetPaymentQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingPayment_ShouldReturnPaymentResponse()
    {
        // Arrange
        var transaction = PaymentTransaction.Create("ref-001", 100.00m, Currency.USD, "test-client");

        _repositoryMock
            .Setup(r => r.GetByIdAsync(transaction.Id, default))
            .ReturnsAsync(transaction);

        // Act
        var result = await _handler.Handle(new GetPaymentQuery(transaction.Id), default);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(transaction.Id);
        result.ReferenceId.Should().Be("ref-001");
        result.Status.Should().Be("Pending");
    }

    [Fact]
    public async Task Handle_NonExistingPayment_ShouldThrowNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetByIdAsync(id, default))
            .ReturnsAsync((PaymentTransaction?)null);

        // Act
        var act = async () => await _handler.Handle(new GetPaymentQuery(id), default);

        // Assert
        await act.Should().ThrowAsync<ApiException>()
            .WithMessage($"*{id}*");
    }
}
using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services.Repositories;

namespace PaymentGateway.Api.Tests.Services.Repositories;

public class PaymentsRepositoryTests
{
    [Fact]
    public async Task GetPaymentById_Success()
    {
        // Arrange
        var repository = new PaymentsRepository();

        var payment = new PaymentResponse
        {
            Id = Guid.NewGuid(),
            Status = PaymentStatus.Authorized,
            CardNumberLastFour = "5791",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 1050
        };

        repository.AddPaymentResponse(payment);

        // Act
        var result = await repository.GetPaymentByIdAsync(payment.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(payment.Id, result!.Id);
    }

    [Fact]
    public async Task GetPaymentById_Fails_PaymentResponseDoesNotExist()
    {
        // Arrange
        var repository = new PaymentsRepository();

        // Act
        var result = await repository.GetPaymentByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }
}
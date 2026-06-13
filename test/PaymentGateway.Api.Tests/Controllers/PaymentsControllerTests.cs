using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Services.Validators;

namespace PaymentGateway.Api.Tests.Controllers;

public class PaymentsControllerTests
{
    private readonly Random _random = new();
    private class TestPaymentService : IPaymentService
    {
        public PaymentResponse? PaymentToRetrieve { get; set; }
        public async Task<PaymentResponse?> RetrievePaymentDetailsAsync(Guid id)
        {
            return PaymentToRetrieve;
        }

        public Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request)
        {
            return Task.FromResult(new PaymentResponse
            {
                Id = Guid.NewGuid(),
                CardNumberLastFour = request.CardNumber[^4..],
                ExpiryMonth = request.ExpiryMonth,
                ExpiryYear = request.ExpiryYear,
                Currency = request.Currency,
                Amount = request.Amount
            });
        }
    }

    private class TestPaymentRequestValidator : IPaymentRequestValidator
    {
        public List<string> Validate(PaymentRequest request)
        {
            return new List<string>();
        }
    }

    private class InvalidPaymentRequestValidator : IPaymentRequestValidator
    {
        public List<string> Validate(PaymentRequest request)
        {
            return new List<string>
            {
                "Card number is required.",
                "Unsupported currency. Supported currencies are: GBP, EUR, USD."
            };
        }
    }

    #region RetrievesPayment

    [Fact]
    public async Task RetrievesPayment_Success()
    {
        var payment = new PaymentResponse
        {
            Id = Guid.NewGuid(),
            CardNumberLastFour = "5791",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 1050
        };

        var paymentService = new TestPaymentService
        {
            PaymentToRetrieve = payment
        };

        var controller = new PaymentsController(
            paymentService,
            new TestPaymentRequestValidator(),
            NullLogger<PaymentsController>.Instance);

        var result = await controller.GetPaymentAsync(payment.Id);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var paymentResponse = Assert.IsType<PaymentResponse>(okResult.Value);

        Assert.Equal(payment.Id, paymentResponse.Id);
    }

    [Fact]
    public async Task RetrievesPayment_Fail_PaymentNotFound()
    {
        var controller = new PaymentsController(
            new TestPaymentService { PaymentToRetrieve = null },
            new TestPaymentRequestValidator(),
            NullLogger<PaymentsController>.Instance);

        var result = await controller.GetPaymentAsync(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
    }

    #endregion

    #region ProcessesPayment

    [Fact]
    public async Task ProcessPayment_Success()
    {
        // Arrange
        var paymentRequest = new PaymentRequest
        {
            CardNumber = "1234567890135791",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 1050,
            Cvv = "123"
        };

        var controller = new PaymentsController(
            new TestPaymentService(),
            new TestPaymentRequestValidator(),
            NullLogger<PaymentsController>.Instance);

        // Act
        var result = await controller.ProcessPaymentAsync(paymentRequest);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var paymentResponse = Assert.IsType<PaymentResponse>(okResult.Value);

        Assert.NotEqual(Guid.Empty, paymentResponse.Id);
        Assert.Equal("5791", paymentResponse.CardNumberLastFour);
        Assert.Equal("GBP", paymentResponse.Currency);
        Assert.Equal(1050, paymentResponse.Amount);
    }

    [Fact]
    public async Task ProcessPayment_Fail_InvalidPaymentRequest()
    {
        // Arrange
        var request = new PaymentRequest
        {
            CardNumber = "",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "JPY",
            Amount = 1050,
            Cvv = "123"
        };

        var controller = new PaymentsController(
            new TestPaymentService(),
            new InvalidPaymentRequestValidator(),
            NullLogger<PaymentsController>.Instance);

        // Act
        var result = await controller.ProcessPaymentAsync(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    #endregion
}
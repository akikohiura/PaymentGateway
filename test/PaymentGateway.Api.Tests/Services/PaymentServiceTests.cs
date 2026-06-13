using Microsoft.Extensions.Logging.Abstractions;

using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Services.BankClient;
using PaymentGateway.Api.Services.Repositories;

namespace PaymentGateway.Api.Tests.Services;

public class PaymentServiceTests
{
    [Fact]
    public async Task ProcessPaymentAsync_Success_BankAuthorisesPayment()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentService(repository, new AuthorisingBankSimulatorClient(), NullLogger<PaymentService>.Instance);

        var request = CreateValidRequest();

        var response = await service.ProcessPaymentAsync(request);

        Assert.Equal(PaymentStatus.Authorized, response.Status);
        Assert.Equal("5791", response.CardNumberLastFour);
    }

    [Fact]
    public async Task ProcessPaymentAsync_Fail_BankDeclinesPayment()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentService(repository, new DecliningBankSimulatorClient(), NullLogger<PaymentService>.Instance);

        var request = CreateValidRequest();

        var response = await service.ProcessPaymentAsync(request);

        Assert.Equal(PaymentStatus.Declined, response.Status);
    }

    [Fact]
    public async Task ProcessPaymentAsync_Success_SavesPaymentToRepository()
    {
        var repository = new PaymentsRepository();
        var service = new PaymentService(repository, new AuthorisingBankSimulatorClient(), NullLogger<PaymentService>.Instance);

        var request = CreateValidRequest();

        var response = await service.ProcessPaymentAsync(request);
            
        var savedPayment = await repository.GetPaymentByIdAsync(response.Id);

        Assert.NotNull(savedPayment);
        Assert.Equal(response.Id, savedPayment!.Id);
    }

    private static PaymentRequest CreateValidRequest()
    {
        return new PaymentRequest
        {
            CardNumber = "1234567890135791",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 1050,
            Cvv = "123"
        };
    }

    private class AuthorisingBankSimulatorClient : IBankClient
    {
        public Task<bool> AuthorisePaymentAsync(PaymentRequest request)
        {
            return Task.FromResult(true);
        }
    }

    private class DecliningBankSimulatorClient : IBankClient
    {
        public Task<bool> AuthorisePaymentAsync(PaymentRequest request)
        {
            return Task.FromResult(false);
        }
    }
}
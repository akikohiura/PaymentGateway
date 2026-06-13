using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services.BankClient
{
    public interface IBankClient
    {
        Task<bool> AuthorisePaymentAsync(PaymentRequest paymentRequest);
    }
}

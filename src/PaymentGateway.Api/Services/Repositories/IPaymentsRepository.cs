using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services.Repositories;

public interface IPaymentsRepository
{
    void AddPaymentResponse(PaymentResponse payment);
    Task<PaymentResponse?> GetPaymentByIdAsync(Guid id);
}
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services.Repositories;

public class PaymentsRepository : IPaymentsRepository
{
    private readonly List<PaymentResponse> _payments = new();
    
    public void AddPaymentResponse(PaymentResponse payment)
    {
        _payments.Add(payment);
    }

    public Task<PaymentResponse?> GetPaymentByIdAsync(Guid id)
    {
        var payment = _payments.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(payment);
    }
}
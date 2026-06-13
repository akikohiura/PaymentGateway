using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services.Validators
{
    public interface IPaymentRequestValidator
    {
        List<string> Validate(PaymentRequest request);
    }
}

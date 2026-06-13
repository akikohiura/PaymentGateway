using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services.BankClient;
using PaymentGateway.Api.Services.Repositories;

namespace PaymentGateway.Api.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentsRepository _paymentsRepository;
        private readonly IBankClient _bankSimulatorClient;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IPaymentsRepository paymentsRepository, IBankClient bankSimulatorClient, ILogger<PaymentService> logger)
        {
            _paymentsRepository = paymentsRepository;
            _bankSimulatorClient = bankSimulatorClient;
            _logger = logger;
        }

        public async Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request)
        {
            _logger.LogInformation("Sending payment request to bank simulator.");
            var isAuthorised = await _bankSimulatorClient.AuthorisePaymentAsync(request);
            var normalisedCardNumber = request.CardNumber.Replace(" ", string.Empty);

            var payment = new PaymentResponse
            {
                Id = Guid.NewGuid(),
                Status = isAuthorised ? PaymentStatus.Authorized : PaymentStatus.Declined,
                CardNumberLastFour = normalisedCardNumber[^4..],
                ExpiryMonth = request.ExpiryMonth,
                ExpiryYear = request.ExpiryYear,
                Currency = request.Currency.ToUpperInvariant(),
                Amount = request.Amount
            };

            _paymentsRepository.AddPaymentResponse(payment);
            _logger.LogInformation("Payment {PaymentId} saved with status {PaymentStatus}.", payment.Id, payment.Status);
            return payment;
        }

        public async Task<PaymentResponse?> RetrievePaymentDetailsAsync(Guid id)
        {
            return await _paymentsRepository.GetPaymentByIdAsync(id);
        }
    }
}

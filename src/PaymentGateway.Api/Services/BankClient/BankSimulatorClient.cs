using System.Net;

using PaymentGateway.Api.Models.BankSimulator;
using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Services.BankClient;

public class BankSimulatorClient : IBankClient
{
    private readonly HttpClient _httpClient;

    public BankSimulatorClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> AuthorisePaymentAsync(PaymentRequest paymentRequest)
    {
        var bankPaymentRequest = new BankPaymentRequest
        {
            CardNumber = paymentRequest.CardNumber.Replace(" ", string.Empty),
            ExpiryDate = $"{paymentRequest.ExpiryMonth:D2}/{paymentRequest.ExpiryYear}",
            Currency = paymentRequest.Currency.ToUpperInvariant(),
            Amount = paymentRequest.Amount,
            Cvv = paymentRequest.Cvv
        };

        var response = await _httpClient.PostAsJsonAsync("/payments", bankPaymentRequest);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new InvalidOperationException("Invalid request sent to bank simulator.");
        }

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new HttpRequestException("Bank simulator is unavailable.");
        }

        response.EnsureSuccessStatusCode();

        var bankPaymentResponse = await response.Content.ReadFromJsonAsync<BankPaymentResponse>();

        return bankPaymentResponse?.Authorized ?? false;
    }
}
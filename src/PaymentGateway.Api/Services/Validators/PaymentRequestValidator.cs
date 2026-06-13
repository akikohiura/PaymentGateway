using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services.Helpers;

namespace PaymentGateway.Api.Services.Validators
{
    public class PaymentRequestValidator : IPaymentRequestValidator
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        private static readonly List<string> SupportedCurrencies = new List<string> { "GBP", "EUR", "USD" };

        public PaymentRequestValidator(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public List<string> Validate(PaymentRequest request)
        {
            var errors = new List<string>();

            ValidateCardNumber(request.CardNumber, errors);
            ValidateExpiryDate(request.ExpiryMonth, request.ExpiryYear, _dateTimeProvider, errors);
            ValidateCurrency(request.Currency, errors);
            ValidateAmount(request.Amount, errors);
            ValidateCvv(request.Cvv, errors);

            return errors;
        }

        private static void ValidateCardNumber(string cardNumber, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                errors.Add("Card number is required.");
                return;
            }

            cardNumber = cardNumber.Replace(" ", string.Empty); // Ensure that we ignore spaces in the card number

            if (cardNumber.Length < 14 || cardNumber.Length > 19)
            {
                errors.Add("Card number must be between 14 and 19 characters long.");
                return;
            }

            if (!cardNumber.All(char.IsDigit))
            {
                errors.Add("Card number must contain only numeric characters.");
                return;
            }
        }

        private static void ValidateExpiryDate(int expiryMonth, int expiryYear, IDateTimeProvider datetime, List<string> errors)
        {
            if (expiryMonth < 1 || expiryMonth > 12)
            {
                errors.Add("Expiry month value must be between 1 and 12.");
                return;
            }
  
            var expiryDate = new DateTime(expiryYear, expiryMonth, 1).AddMonths(1).AddDays(-1); // Get the last day of the expiry month

            if (expiryDate < datetime.Now.Date)
            {
                errors.Add("Card has expired.");
                return;
            }
        }

        private static void ValidateCurrency(string currency, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(currency))
            {
                errors.Add("Currency is required.");
                return;
            }

            if (!SupportedCurrencies.Contains(currency))
            {
                errors.Add($"Unsupported currency. Supported currencies are: {string.Join(", ", SupportedCurrencies)}.");
                return;
            }
        }

        private static void ValidateAmount(int amount, List<string> errors)
        {
            // TODO: Add in the readme that the assumption is amount cannot be zero or negative,
            // but this may need to be revisited if we want to support card authorisation without capture,
            // which may require an initial zero amount authorisation.
            //https://docs.solidgate.com/payments/card-payments/zero-amount-authorization/
            if (amount <= 0)
            {
                errors.Add("Amount must be greater than zero.");
                return;
            }
        }

        private static void ValidateCvv(string cvv, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(cvv))
            {
                errors.Add("CVV is required.");
                return;
            }

            if (cvv.Length < 3 || cvv.Length > 4)
            {
                errors.Add("CVV must be 3 or 4 characters long.");
                return;
            }

            if (!cvv.All(char.IsDigit))
            {
                errors.Add("CVV must contain only numeric characters.");
                return;
            }
        }
    }
}

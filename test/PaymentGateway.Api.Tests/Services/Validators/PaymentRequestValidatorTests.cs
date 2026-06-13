using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services.Helpers;
using PaymentGateway.Api.Services.Validators;

namespace PaymentGateway.Api.Tests.Services.Validators;

public class PaymentRequestValidatorTests
{
    private class MockDateTimeProvider : IDateTimeProvider
    {
        public DateTime Now => new DateTime(2026, 1, 1); // Fixed date for testing purposes
    }

    private readonly PaymentRequestValidator _validator = new PaymentRequestValidator(new MockDateTimeProvider());

    private static PaymentRequest CreateValidRequest()
    {
        return new PaymentRequest
        {
            CardNumber = "1234 5678 9013 5791",
            ExpiryMonth = 12,
            ExpiryYear = 2028,
            Currency = "GBP",
            Amount = 1050,
            Cvv = "123"
        };
    }

    [Fact]
    public void Validate_Success_AllFieldsValid()
    {
        var request = CreateValidRequest();

        var errors = _validator.Validate(request);

        Assert.Empty(errors);
    }

    #region Card Number

    [Fact]
    public void Validate_Fail_CardNumberIsMissing()
    {
        var request = CreateValidRequest();
        request.CardNumber = "";

        var errors = _validator.Validate(request);

        Assert.Contains("Card number is required.", errors);
    }

    [Fact]
    public void Validate_Success_CardNumberContainsNoSpaces()
    {
        var request = CreateValidRequest();
        request.CardNumber = "1234567890135791";

        var errors = _validator.Validate(request);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_Fail_CardNumberIsTooShort()
    {
        var request = CreateValidRequest();
        request.CardNumber = "1234 5678 9013"; // 14 characters including spaces, but only 12 characters without spaces

        var errors = _validator.Validate(request);

        Assert.Contains("Card number must be between 14 and 19 characters long.", errors);
    }

    [Fact]
    public void Validate_Fail_CardNumberIsTooLong()
    {
        var request = CreateValidRequest();
        request.CardNumber = "12345678901357913579";

        var errors = _validator.Validate(request);

        Assert.Contains("Card number must be between 14 and 19 characters long.", errors);
    }

    [Fact]
    public void Validate_Fail_CardNumberContainsLetters()
    {
        var request = CreateValidRequest();
        request.CardNumber = "1234XXXXXXXX5791";

        var errors = _validator.Validate(request);

        Assert.Contains("Card number must contain only numeric characters.", errors);
    }

    #endregion

    #region Expiry 
    [Fact]
    public void Validate_Fail_ExpiryMonthIsInvalid()
    {
        var request = CreateValidRequest();
        request.ExpiryMonth = 13;

        var errors = _validator.Validate(request);

        Assert.Contains("Expiry month value must be between 1 and 12.", errors);
    }

    [Fact]
    public void Validate_Fail_CardHasExpired()
    {
        var request = CreateValidRequest();
        request.ExpiryMonth = 12;
        request.ExpiryYear = 2025;

        var errors = _validator.Validate(request);

        Assert.Contains("Card has expired.", errors);
    }

    #endregion

    #region Currency

    [Fact]
    public void Validate_Fail_CurrencyIsMissing()
    {
        var request = CreateValidRequest();
        request.Currency = "";

        var errors = _validator.Validate(request);

        Assert.Contains("Currency is required.", errors);
    }

    [Fact]
    public void Validate_Fail_CurrencyIsUnsupported()
    {
        var request = CreateValidRequest();
        request.Currency = "JPY";

        var errors = _validator.Validate(request);

        Assert.Contains("Unsupported currency. Supported currencies are: GBP, EUR, USD.", errors);
    }

    #endregion

    #region Amount
    [Fact]
    public void Validate_Fail_AmountIsZero()
    {
        var request = CreateValidRequest();
        request.Amount = 0;

        var errors = _validator.Validate(request);

        Assert.Contains("Amount must be greater than zero.", errors);
    }
    
    [Fact]
    public void Validate_Fail_AmountIsNegative()
    {
        var request = CreateValidRequest();
        request.Amount = -100;

        var errors = _validator.Validate(request);

        Assert.Contains("Amount must be greater than zero.", errors);
    }

    #endregion

    #region CVV

    [Fact]
    public void Validate_Fail_CvvIsMissing()
    {
        var request = CreateValidRequest();
        request.Cvv = "";

        var errors = _validator.Validate(request);

        Assert.Contains("CVV is required.", errors);
    }

    [Fact]
    public void Validate_Fail_CvvIsTooShort()
    {
        var request = CreateValidRequest();
        request.Cvv = "12";

        var errors = _validator.Validate(request);

        Assert.Contains("CVV must be 3 or 4 characters long.", errors);
    }

    [Fact]
    public void Validate_Fail_CvvIsTooLong()
    {
        var request = CreateValidRequest();
        request.Cvv = "12345";

        var errors = _validator.Validate(request);

        Assert.Contains("CVV must be 3 or 4 characters long.", errors);
    }

    [Fact]
    public void Validate_Fail_CvvContainsNonNumericCharacters()
    {
        var request = CreateValidRequest();
        request.Cvv = "12A";

        var errors = _validator.Validate(request);

        Assert.Contains("CVV must contain only numeric characters.", errors);
    }

    #endregion
}
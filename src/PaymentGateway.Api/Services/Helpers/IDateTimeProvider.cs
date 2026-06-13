namespace PaymentGateway.Api.Services.Helpers
{
    public interface IDateTimeProvider
    {
        DateTime Now { get; }
    }
}

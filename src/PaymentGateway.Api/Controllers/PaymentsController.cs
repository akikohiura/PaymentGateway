using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Services.Validators;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
// https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-8.0
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IPaymentRequestValidator _paymentRequestValidator;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService paymentService, IPaymentRequestValidator paymentRequestValidator, ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _paymentRequestValidator = paymentRequestValidator;
        _logger = logger;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentResponse>> GetPaymentAsync(Guid id)
    {
        _logger.LogInformation("Retrieving payment with ID {PaymentId}.", id);
        var payment = await _paymentService.RetrievePaymentDetailsAsync(id);

        if (payment is null)
        {
            _logger.LogWarning("Payment with ID {PaymentId} not found.", id);
            return NotFound();
        }

        // Ok is just a shortcut/helper method that creates an OkObjectResult.
        return new OkObjectResult(payment);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> ProcessPaymentAsync([FromBody] PaymentRequest request)
    {
        var validationErrors = _paymentRequestValidator.Validate(request);

        if (validationErrors.Any())
        {
            _logger.LogWarning("Payment request validation failed. Errors: {@Errors}", validationErrors);

            return BadRequest(new
            {
                Status = PaymentStatus.Rejected,
                Errors = validationErrors
            });
        }

        try
        {
            _logger.LogInformation("Processing payment request.");
            var paymentResponse = await _paymentService.ProcessPaymentAsync(request);

            _logger.LogInformation("Payment processed with ID {PaymentId}.", paymentResponse.Id);

            return Ok(paymentResponse);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Bank simulator rejected the gateway request.");

            return StatusCode(StatusCodes.Status502BadGateway, "Bank simulator rejected the gateway request.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Bank simulator is unavailable.");

            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Bank simulator is unavailable.");
        }
    }
}
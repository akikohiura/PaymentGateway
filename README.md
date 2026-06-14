# Running Locally

## Prerequisites

To run the payment gateway locally, you will need:

* .NET 8 SDK
* Docker Desktop

## Start the bank simulator

The provided bank simulator must be running before processing payments through the payment gateway.

From the repository root, run:

```bash
docker-compose up
```

The bank simulator runs on:

```text
http://localhost:8080/payments
```

The simulator should not be called directly by merchants. It is called by the payment gateway when processing a valid payment request.

## Start the payment gateway API

In a second terminal, run:

```bash
dotnet run --project src/PaymentGateway.Api
```

Swagger will be available at the URL shown in the terminal, for example:

```text
https://localhost:7092/swagger/index.html
```

The exact port may vary depending on the local launch settings.

## Run manual tests

### Example payment request

Send a `POST` request to the payment gateway API:

```text
POST https://localhost:7092/api/Payments
```

Example request body:

```json
{
  "cardNumber": "2222405343248877",
  "expiryMonth": 4,
  "expiryYear": 2028,
  "currency": "GBP",
  "amount": 100,
  "cvv": "123"
}
```

Expected behaviour:

* A card number ending in an odd number, for example `1`, `3`, `5`, `7` or `9`, should result in an authorized payment.
* A card number ending in an even number, for example `2`, `4`, `6` or `8`, should result in a declined payment.
* A card number ending in `0` should result in a bank unavailable response.

### Example retrieve payment request

After successfully processing a payment, use the returned payment ID to retrieve the stored payment details:

```text
GET https://localhost:7092/api/Payments/{paymentId}
```

The response includes safe payment details only, such as the payment ID, status, amount, currency, expiry details and the last four card digits.

## Run automated tests

From the repository root, run:

```bash
dotnet test
```

# Assumptions

## Supported currencies

To keep the implementation simple and focused on the challenge requirements, only the following ISO currency codes are supported:

* GBP
* EUR
* USD

Additional currencies can be added by extending the supported currency list within the validator.

## Amount validation

The payment amount must be greater than zero.

This implementation does not support zero-value authorisation requests. While some payment providers support card verification through zero-amount authorisations, this behaviour is outside the scope of the challenge.

## Card number formatting

Spaces within card numbers are ignored during validation and processing.

The card number must contain between 14 and 19 numeric characters after spaces have been removed.

## Storage

Payments are stored in-memory using a repository implementation backed by a collection.

This approach was chosen to keep the solution simple and focused on the payment processing requirements.

As a result, payment data is lost when the application restarts.

# Design Decisions

## Validation

Request validation is performed by the payment gateway before any call is made to the bank simulator.

Invalid requests are rejected immediately and do not result in external bank calls.

## Bank Simulator Integration

The payment gateway integrates with the provided bank simulator using `HttpClient`.

The payment gateway accepts its own request model and maps it to the bank simulator request format before calling the simulator.

## Sensitive Data

Only the last four digits of the card number are stored and returned.

The CVV is used only for payment processing and is not stored.

# Test Evidence

## Automated Tests

The solution contains automated tests covering:

* Payment controller
* Payment repository
* Payment request validator
* Payment service

A screenshot of the successful automated test run can be found in:

`docs/test-evidence/automated-testing/automated-test-results.png`

## Manual Tests

On top of automated tests, manual testing was performed against the running application and bank simulator.

The following scenarios were covered:

* `rejected-invalid-request.png`: invalid request, for example missing card number and unsupported currency
* `authorized-payment.png`: card number ending in an odd number
* `declined-payment.png`: card number ending in an even number
* `bank-unavailable.png`: card number ending in `0`
* `payment-id-does-not-exist.png`: payment ID does not exist
* `payment-id-exists.png`: payment ID exists

Manual testing screenshots can be found in:

`docs/test-evidence/manual-testing/`

# Future Improvements

* Persist payments in a database rather than memory.
* Support additional ISO currency codes.
* Move the bank simulator URL into configuration rather than hard-coding it.
* Add integration tests against the running bank simulator.
* Add idempotency support for payment processing requests to prevent duplicate payments if a merchant retries the same request.
* Add retry and timeout handling around calls to the bank simulator.
* Improve error response models so validation and downstream bank errors follow a consistent API contract.
* Add support for multiple acquiring bank implementations through the existing bank client abstraction.
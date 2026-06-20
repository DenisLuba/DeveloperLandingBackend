# Quickstart: Developer Landing Backend API

## Prerequisites

- .NET 8 SDK
- SMTP server credentials for email delivery
- OpenAI API key if AI analysis should use the provider instead of fallback

## Configuration

Use appsettings for non-secret defaults and environment variables or user secrets for secrets.

Required settings:
- `Cors__AllowedOrigins__0`: landing page origin, for example `https://example.com`
- `Email__Host`: SMTP host
- `Email__Port`: SMTP port
- `Email__From`: sender address
- `Email__To`: recipient address
- `Email__Username`: SMTP username, store as secret
- `Email__Password`: SMTP password, store as secret
- `OpenAI__ApiKey`: OpenAI API key, store as secret
- `OpenAI__Model`: model name
- `Storage__MetricsPath`: path to `metrics.json`
- `Storage__RateLimitPath`: path to `rate-limit.json`
- `RateLimit__WindowMinutes`: rate-limit window
- `RateLimit__MaxRequests`: allowed requests per window

## Run

```powershell
dotnet restore
dotnet build
dotnet run --project src/DeveloperLandingBackend.Api
```

Open Swagger/OpenAPI in the browser using the URL printed by the application, typically:

```text
https://localhost:5001/swagger
```

## Example Contact Request

```powershell
Invoke-RestMethod `
  -Method Post `
  -Uri "https://localhost:5001/api/contact" `
  -ContentType "application/json" `
  -Body '{
    "name": "Ivan Petrov",
    "phone": "+7 999 123-45-67",
    "email": "ivan@example.com",
    "comment": "Hello, I would like to discuss a backend project for my company."
  }'
```

Expected result: success status, classification, sentiment, short draft response, and an AI
fallback flag.

## Validation Example

```powershell
Invoke-RestMethod `
  -Method Post `
  -Uri "https://localhost:5001/api/contact" `
  -ContentType "application/json" `
  -Body '{
    "name": "I",
    "phone": "bad-phone",
    "email": "bad-email",
    "comment": "short"
  }'
```

Expected result: field-level validation errors and no email delivery.

## Health

```powershell
Invoke-RestMethod -Method Get -Uri "https://localhost:5001/api/health"
```

Expected result: service status, storage readiness, email configuration readiness, AI
configuration readiness, and fallback availability.

## Metrics

```powershell
Invoke-RestMethod -Method Get -Uri "https://localhost:5001/api/metrics"
```

Expected result: aggregate counters only, with no personal contact data.

## AI Fallback Check

Remove or omit `OpenAI__ApiKey`, run the service, and submit a valid contact request.

Expected result: the contact still completes, `usedFallback` is true, classification is
`other`, sentiment is `neutral`, and metrics count an AI fallback.

## Tests

```powershell
dotnet test
```

Focus tests on DTO validation, contact workflow ordering, rate-limit decisions, AI fallback,
email delivery result handling, metrics updates, and controller response contracts.

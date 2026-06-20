# Research: Developer Landing Backend API

## Decision: .NET 8 ASP.NET Core Web API with Controllers

**Rationale**: Controllers match the requested HTTP endpoint model and make Swagger/OpenAPI
contracts straightforward. .NET 8 is the requested runtime and is appropriate for a small
backend service.

**Alternatives considered**: Minimal APIs were rejected because the user explicitly requested
Controllers and the constitution requires thin controller boundaries.

## Decision: Layered solution with Api, Application, Infrastructure, Domain projects

**Rationale**: The requested folders map directly to the constitution. Controllers stay thin,
application services own workflow orchestration, infrastructure owns file persistence, SMTP,
OpenAI HttpClient, and System.Text.Json serialization, and domain contains shared enums and
models.

**Alternatives considered**: A single project was rejected because it would make controller
business logic and infrastructure coupling easier to introduce.

## Decision: FluentValidation for request validation

**Rationale**: FluentValidation expresses name, phone, email, and comment rules in a dedicated
validator instead of controller code. It supports deterministic field-level validation errors.

**Alternatives considered**: Data annotations were rejected because the user requested
FluentValidation and richer validation messages are easier to centralize there.

## Decision: File-backed repositories for metrics and rate-limit state

**Rationale**: The feature explicitly requires `metrics.json` and `rate-limit.json`.
Repositories will encapsulate file path configuration, System.Text.Json serialization,
initialization of missing files, and safe handling of empty/corrupt files.

**Alternatives considered**: Database or in-memory storage were rejected because they conflict
with the requested infrastructure. In-memory state alone would not preserve metrics across
service restarts.

## Decision: OpenAI API integration through HttpClient abstraction

**Rationale**: A typed infrastructure handler can call OpenAI through HttpClient while the
application layer depends on an interface. Missing configuration, timeout, quota, HTTP, and
parse failures return fallback analysis instead of throwing through the contact workflow.

**Alternatives considered**: Direct SDK usage was rejected because the user requested
HttpClient. Calling OpenAI from controllers was rejected by the constitution.

## Decision: SMTP email sender through infrastructure handler

**Rationale**: SMTP configuration is deployment-specific and secret-bearing, so it belongs in
infrastructure behind an application interface. Contact workflow can count success/failure and
return a user-safe delivery result.

**Alternatives considered**: Third-party email APIs were rejected because the user requested
SMTP.

## Decision: Serilog file logging and global exception middleware

**Rationale**: Serilog file logs satisfy the constitution and provide diagnosis for validation,
rate-limit, AI fallback, email, metrics, and unexpected failures. Global exception middleware
ensures safe error responses and avoids duplicated controller try/catch logic.

**Alternatives considered**: Console-only logging was rejected because file logging is required.

## Decision: CORS from appsettings/environment variables

**Rationale**: Landing-page origins differ by environment. Binding CORS options from
configuration avoids hard-coded origins and supports user secrets or environment variables for
deployment.

**Alternatives considered**: Allow-all CORS was rejected because it is too broad for a public
contact endpoint.

## Decision: xUnit tests if time permits

**Rationale**: xUnit is a standard .NET test framework and can cover validators, application
workflow, file repositories, OpenAI fallback, and controller contracts. The user explicitly
marked tests as conditional.

**Alternatives considered**: MSTest/NUnit were not selected because xUnit was requested.

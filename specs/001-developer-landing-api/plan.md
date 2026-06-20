# Implementation Plan: Developer Landing Backend API

**Branch**: `001-developer-landing-api` | **Date**: 2026-06-20 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-developer-landing-api/spec.md`

## Summary

Build a backend-first .NET 8 ASP.NET Core Web API for a developer landing page contact
workflow. The API accepts contact submissions, validates DTOs, applies rate limiting, runs
OpenAI-based analysis with graceful fallback, sends SMTP email, updates file-backed metrics,
and exposes health and metrics endpoints. Email delivery failure is returned as a safe HTTP
500 error; AI fallback still allows contact processing. The implementation follows layered architecture:
Controllers -> Application Services -> Infrastructure Repositories/Handlers.

## Technical Context

**Language/Version**: C# / .NET 8 / ASP.NET Core Web API with Controllers

**Primary Dependencies**: ASP.NET Core Controllers, FluentValidation, Serilog file sinks,
Swagger/OpenAPI, System.Text.Json, HttpClient, SMTP email support, xUnit if time permits

**Storage**: File-based repositories using `metrics.json` and `rate-limit.json`

**Testing**: `dotnet test` with xUnit in `tests/DeveloperLandingBackend.Tests` if time permits

**Target Platform**: Backend Web API runtime

**Project Type**: Backend web service

**Performance Goals**: Valid contact submissions complete within 5 seconds under normal
single-user landing-page traffic; health and metrics responses return quickly enough for
operational checks.

**Constraints**: Controllers contain no business logic; secrets and deployment-specific
configuration come from appsettings overlays, environment variables, or user secrets; OpenAI
failures must not block contact delivery; metrics must not expose personal contact details.

**Scale/Scope**: Small public landing-page backend with one write endpoint, two read
endpoints, file-backed state, SMTP notification, AI triage, and README documentation.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Backend-first: PASS. The feature is only an ASP.NET Core Web API backend.
- Layering: PASS. Controllers route to application services; infrastructure owns file
  repositories, SMTP, OpenAI HttpClient, logging adapters, and rate-limit persistence.
- DTOs/validation: PASS. `ContactRequestDto`, response DTOs, and FluentValidation rules are
  planned for every endpoint contract.
- Observability/API docs: PASS. Serilog file logging and Swagger/OpenAPI are required outputs.
- Configuration/secrets: PASS. CORS, SMTP, OpenAI, rate-limit, and file paths are configured
  from appsettings/environment variables/user secrets; no secrets are committed.
- OpenAI resilience: PASS. AI integration is isolated behind an application interface and has
  fallback classification, sentiment, draft response, logging, and metrics.

**Post-Design Re-check**: PASS. `research.md`, `data-model.md`, `contracts/openapi.yaml`, and
`quickstart.md` preserve the same gates with no justified violations.

## Project Structure

### Documentation (this feature)

```text
specs/001-developer-landing-api/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
src/
├── DeveloperLandingBackend.Api/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Options/
│   └── Program.cs
├── DeveloperLandingBackend.Application/
│   ├── Contacts/
│   │   ├── Dtos/
│   │   ├── Services/
│   │   └── Validators/
│   ├── Health/
│   ├── Metrics/
│   └── Abstractions/
├── DeveloperLandingBackend.Infrastructure/
│   ├── Ai/
│   ├── Email/
│   ├── Metrics/
│   ├── RateLimiting/
│   └── Serialization/
└── DeveloperLandingBackend.Domain/
    ├── Contacts/
    ├── Metrics/
    └── RateLimiting/

tests/
└── DeveloperLandingBackend.Tests/
```

**Structure Decision**: Use the four-project layered architecture supplied by the user and
required by the constitution. Keep HTTP concerns in `DeveloperLandingBackend.Api`,
orchestration and DTO validation in `DeveloperLandingBackend.Application`, persistence and
external integrations in `DeveloperLandingBackend.Infrastructure`, and shared domain models
or enums in `DeveloperLandingBackend.Domain`.

## Complexity Tracking

No constitution violations.

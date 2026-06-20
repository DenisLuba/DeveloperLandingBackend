<!--
Sync Impact Report
Version change: template -> 1.0.0
Modified principles:
- template placeholders -> Backend-First ASP.NET Core API; Layered Architecture;
  DTO Contracts and Validation; Observability and API Discoverability; Secure
  Configuration and AI Resilience
Added sections: Backend Constraints; Development Workflow
Removed sections: none
Templates requiring updates:
- .specify/templates/plan-template.md: ✅ updated
- .specify/templates/spec-template.md: ✅ updated
- .specify/templates/tasks-template.md: ✅ updated
- .specify/templates/commands/*.md: ⚠ pending (directory not present)
Follow-up TODOs: none
-->
# DeveloperLandingBackend Constitution

## Core Principles

### I. Backend-First ASP.NET Core API
All implementation MUST prioritize the backend service surface before any client or UI work.
Production code MUST be written in C# on ASP.NET Core Web API unless a plan explicitly
documents a narrower non-production artifact. Every feature MUST expose behavior through
HTTP API contracts appropriate for Swagger/OpenAPI.

Rationale: The project is a backend service; API behavior is the product boundary.

### II. Layered Architecture
Code MUST follow the Controllers -> Application Services -> Infrastructure
Repositories/Handlers flow. Controllers MUST remain thin: request binding, authorization
handoff, DTO validation handoff, response mapping, and status-code selection only.
Business rules, orchestration, persistence access, external service calls, and AI prompts
MUST live outside controllers in application or infrastructure layers.

Rationale: Clear layer ownership keeps business behavior testable and prevents HTTP concerns
from spreading through the domain.

### III. DTO Contracts and Validation
All inbound and outbound API data MUST use DTOs rather than exposing persistence models or
internal service types. Inbound DTOs MUST have explicit validation rules, and invalid input
MUST produce deterministic API errors. Feature specs MUST identify request/response DTOs and
validation outcomes for every endpoint they introduce or change.

Rationale: DTO boundaries protect internal models and make API behavior stable for clients.

### IV. Observability and API Discoverability
The application MUST use Serilog for structured file logging of operationally meaningful
events and failures. New API endpoints MUST be represented in Swagger/OpenAPI with accurate
schemas and response codes. Error handling MUST preserve useful logs while returning safe
client-facing messages.

Rationale: File logs support diagnosis in local and deployed environments, and OpenAPI keeps
the backend contract inspectable.

### V. Secure Configuration and AI Resilience
Configuration secrets, credentials, API keys, and deployment-specific values MUST come from
environment variables, user secrets, or an equivalent secret store; they MUST NOT be committed.
OpenAI integration MUST be isolated behind application or infrastructure abstractions and
MUST provide graceful fallback behavior for missing configuration, provider failures, timeouts,
or quota errors.

Rationale: Secret hygiene is mandatory, and AI features must degrade predictably instead of
breaking core backend workflows.

## Backend Constraints

The default project shape is an ASP.NET Core Web API with layered folders or projects that
separate controllers, application services, DTOs, validation, infrastructure repositories,
infrastructure handlers, configuration, and logging setup. Any plan that deviates from this
shape MUST record the reason in Complexity Tracking.

Persistence and external integrations MUST be accessed through infrastructure repositories
or handlers, not directly from controllers. OpenAI-specific code MUST be replaceable or
disableable without changing controller code. Swagger/OpenAPI and Serilog file logging are
baseline capabilities for runnable backend features.

## Development Workflow

Feature specifications MUST describe API behavior in user-visible terms and call out DTOs,
validation rules, failure modes, configuration requirements, and OpenAI fallback behavior
when applicable. Implementation plans MUST pass the Constitution Check before research and
again after design.

Tasks MUST be organized so backend foundation work happens before user-story implementation:
project/layer setup, configuration, logging, Swagger/OpenAPI, DTOs, validation, application
services, infrastructure handlers/repositories, and controller wiring. Reviews MUST reject
business logic in controllers, committed secrets, missing validation, missing OpenAPI updates,
and AI integrations without graceful fallback.

## Governance

This constitution supersedes conflicting project practices and templates. Amendments MUST
update this file, include a Sync Impact Report, and propagate changes to affected Spec Kit
templates or document pending follow-up. Versioning follows semantic versioning: MAJOR for
incompatible principle removals or redefinitions, MINOR for added principles or materially
expanded governance, and PATCH for clarifications that do not change obligations.

Compliance review is required for every feature plan and code review. Any exception MUST be
documented in the plan's Complexity Tracking table with the reason and rejected simpler
alternative.

**Version**: 1.0.0 | **Ratified**: 2026-06-20 | **Last Amended**: 2026-06-20

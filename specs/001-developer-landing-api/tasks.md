# Tasks: Developer Landing Backend API

**Input**: Design documents from `/specs/001-developer-landing-api/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/openapi.yaml, quickstart.md

**Tests**: Included because the user requested basic tests if time permits.

**Organization**: Tasks are grouped by user story to preserve independently testable increments.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel after dependencies are complete
- **[Story]**: Which user story the task belongs to
- Every task includes an exact file path and acceptance criteria

## Path Conventions

- API project: `src/DeveloperLandingBackend.Api/`
- Application project: `src/DeveloperLandingBackend.Application/`
- Infrastructure project: `src/DeveloperLandingBackend.Infrastructure/`
- Domain project: `src/DeveloperLandingBackend.Domain/`
- Test project: `tests/DeveloperLandingBackend.Tests/`
- Feature docs: `specs/001-developer-landing-api/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the .NET 8 layered solution without collapsing architecture into one project.

- [X] T001 Create `DeveloperLandingBackend.sln` with .NET 8 solution metadata; Acceptance: solution opens with no missing project references.
- [X] T002 Create ASP.NET Core Web API Controllers project in `src/DeveloperLandingBackend.Api/DeveloperLandingBackend.Api.csproj`; Acceptance: project targets `net8.0` and is not a Minimal API-only setup.
- [X] T003 Create class library project in `src/DeveloperLandingBackend.Application/DeveloperLandingBackend.Application.csproj`; Acceptance: project targets `net8.0`.
- [X] T004 Create class library project in `src/DeveloperLandingBackend.Infrastructure/DeveloperLandingBackend.Infrastructure.csproj`; Acceptance: project targets `net8.0`.
- [X] T005 Create class library project in `src/DeveloperLandingBackend.Domain/DeveloperLandingBackend.Domain.csproj`; Acceptance: project targets `net8.0`.
- [X] T006 Create xUnit test project in `tests/DeveloperLandingBackend.Tests/DeveloperLandingBackend.Tests.csproj`; Acceptance: project targets `net8.0` and references xUnit packages.
- [X] T007 Add all projects to `DeveloperLandingBackend.sln`; Acceptance: `dotnet sln DeveloperLandingBackend.sln list` shows all five projects.
- [X] T008 Configure project references in `src/DeveloperLandingBackend.Api/DeveloperLandingBackend.Api.csproj`; Acceptance: Api references Application and Infrastructure only.
- [X] T009 Configure project references in `src/DeveloperLandingBackend.Application/DeveloperLandingBackend.Application.csproj`; Acceptance: Application references Domain only.
- [X] T010 Configure project references in `src/DeveloperLandingBackend.Infrastructure/DeveloperLandingBackend.Infrastructure.csproj`; Acceptance: Infrastructure references Application and Domain only.
- [X] T011 Configure project references in `tests/DeveloperLandingBackend.Tests/DeveloperLandingBackend.Tests.csproj`; Acceptance: Tests reference Api, Application, Infrastructure, and Domain.
- [X] T012 Add NuGet dependencies to `src/DeveloperLandingBackend.Api/DeveloperLandingBackend.Api.csproj`; Acceptance: includes FluentValidation ASP.NET Core integration, Serilog ASP.NET Core, Serilog file sink, and Swagger/OpenAPI packages.
- [X] T013 Add NuGet dependencies to `src/DeveloperLandingBackend.Infrastructure/DeveloperLandingBackend.Infrastructure.csproj`; Acceptance: includes dependencies needed for SMTP, configuration binding, and resilient HttpClient usage without adding secrets.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared contracts, configuration, middleware, logging, and dependency injection before user stories.

**Critical**: No user story work can begin until this phase is complete.

- [X] T014 Create domain enum `RequestClassification` in `src/DeveloperLandingBackend.Domain/Contacts/RequestClassification.cs`; Acceptance: values are `job_offer`, `project_request`, `question`, `spam`, and `other`.
- [X] T015 Create domain enum `Sentiment` in `src/DeveloperLandingBackend.Domain/Contacts/Sentiment.cs`; Acceptance: values are `positive`, `neutral`, and `negative`.
- [X] T016 Create domain enum `AiProviderStatus` in `src/DeveloperLandingBackend.Domain/Contacts/AiProviderStatus.cs`; Acceptance: values cover completed, not configured, timeout, provider error, parse error, and quota error.
- [X] T017 Create domain enum `EmailDeliveryStatus` in `src/DeveloperLandingBackend.Domain/Contacts/EmailDeliveryStatus.cs`; Acceptance: values cover sent, configuration missing, SMTP error, and unexpected error.
- [X] T018 Create domain model `ContactRequest` in `src/DeveloperLandingBackend.Domain/Contacts/ContactRequest.cs`; Acceptance: contains name, phone, email, comment, received UTC timestamp, and request identity.
- [X] T019 Create domain model `AiAnalysisResult` in `src/DeveloperLandingBackend.Domain/Contacts/AiAnalysisResult.cs`; Acceptance: contains classification, sentiment, draft response, fallback flag, and provider status.
- [X] T020 Create domain model `EmailDeliveryResult` in `src/DeveloperLandingBackend.Domain/Contacts/EmailDeliveryResult.cs`; Acceptance: contains success flag, status, optional message id, and safe error category.
- [X] T021 Create domain model `RateLimitRecord` in `src/DeveloperLandingBackend.Domain/RateLimiting/RateLimitRecord.cs`; Acceptance: contains identity, attempts, and optional last rejected timestamp.
- [X] T022 Create domain model `MetricsSnapshot` in `src/DeveloperLandingBackend.Domain/Metrics/MetricsSnapshot.cs`; Acceptance: contains accepted, validation failure, rate-limited, AI fallback, email, classification, sentiment, and last updated counters.
- [X] T023 Create application abstractions in `src/DeveloperLandingBackend.Application/Abstractions/IContactService.cs`; Acceptance: defines a single contact workflow entry point and exposes no infrastructure types.
- [X] T024 [P] Create application abstraction `IRateLimitService` in `src/DeveloperLandingBackend.Application/Abstractions/IRateLimitService.cs`; Acceptance: supports allow/reject decisions by request identity.
- [X] T025 [P] Create application abstraction `IMetricsService` in `src/DeveloperLandingBackend.Application/Abstractions/IMetricsService.cs`; Acceptance: supports validation failure, rate-limit, accepted, AI fallback, email, and snapshot operations.
- [X] T026 [P] Create application abstraction `IAiAnalysisService` in `src/DeveloperLandingBackend.Application/Abstractions/IAiAnalysisService.cs`; Acceptance: analyzes a contact request and always returns `AiAnalysisResult`.
- [X] T027 [P] Create application abstraction `IEmailService` in `src/DeveloperLandingBackend.Application/Abstractions/IEmailService.cs`; Acceptance: sends contact notification and returns `EmailDeliveryResult`.
- [X] T028 [P] Create application abstraction `IMetricsRepository` in `src/DeveloperLandingBackend.Application/Abstractions/IMetricsRepository.cs`; Acceptance: loads and saves `MetricsSnapshot`.
- [X] T029 [P] Create application abstraction `IRateLimitRepository` in `src/DeveloperLandingBackend.Application/Abstractions/IRateLimitRepository.cs`; Acceptance: loads and saves `RateLimitRecord` collections.
- [X] T030 Create DTO `ErrorResponseDto` in `src/DeveloperLandingBackend.Application/Common/Dtos/ErrorResponseDto.cs`; Acceptance: matches `contracts/openapi.yaml` safe error response shape.
- [X] T031 Create DTO `ValidationProblemResponseDto` in `src/DeveloperLandingBackend.Application/Common/Dtos/ValidationProblemResponseDto.cs`; Acceptance: returns message and field-level error dictionary.
- [X] T032 Create options `CorsOptions` in `src/DeveloperLandingBackend.Api/Options/CorsOptions.cs`; Acceptance: binds `Cors:AllowedOrigins` from configuration.
- [X] T033 Create options `StorageOptions` in `src/DeveloperLandingBackend.Api/Options/StorageOptions.cs`; Acceptance: binds metrics and rate-limit file paths.
- [X] T034 Create options `RateLimitOptions` in `src/DeveloperLandingBackend.Api/Options/RateLimitOptions.cs`; Acceptance: binds window minutes and max requests.
- [X] T035 Create options `EmailOptions` in `src/DeveloperLandingBackend.Api/Options/EmailOptions.cs`; Acceptance: binds SMTP host, port, from, to, username, and password without hard-coded secrets.
- [X] T036 Create options `OpenAiOptions` in `src/DeveloperLandingBackend.Api/Options/OpenAiOptions.cs`; Acceptance: binds API key, model, endpoint, and timeout without hard-coded secrets.
- [X] T037 Configure non-secret defaults in `src/DeveloperLandingBackend.Api/appsettings.json`; Acceptance: includes CORS, storage paths, rate-limit defaults, Serilog file path `logs/app.log`, email placeholders, and OpenAI placeholders with no secrets.
- [X] T038 Configure development overrides in `src/DeveloperLandingBackend.Api/appsettings.Development.json`; Acceptance: includes local storage paths and local CORS origins with no secrets.
- [X] T039 Create environment variable sample in `.env.example`; Acceptance: documents all required SMTP, OpenAI, CORS, storage, and rate-limit variables with placeholder values only.
- [X] T040 Configure Serilog request logging in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: writes structured logs to `logs/app.log`.
- [X] T041 Configure Swagger/OpenAPI in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: `/swagger` is available in development and includes controller endpoints.
- [X] T042 Configure CORS policy from configuration in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: allowed origins come from configuration and no allow-all policy is used by default.
- [X] T043 Configure FluentValidation registration in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: validators from Application are registered for API requests.
- [X] T044 Create global exception middleware in `src/DeveloperLandingBackend.Api/Middleware/GlobalExceptionMiddleware.cs`; Acceptance: logs unexpected exceptions and returns safe `ErrorResponseDto`.
- [X] T045 Register `GlobalExceptionMiddleware` in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: middleware is registered before controllers/endpoints and returns safe `ErrorResponseDto` for unhandled exceptions.
- [X] T046 Register layered services in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: Program registers Application and Infrastructure dependencies without business logic.

---

## Phase 3: User Story 1 - Submit Contact Request (Priority: P1) MVP

**Goal**: A visitor can submit contact data and receive a clear success or failure result after validation, rate limiting, AI analysis, email sending, and metrics update.

**Independent Test**: Submit valid, invalid, and over-limit contact requests; verify response, email outcome, AI/fallback outcome, and metrics updates.

### Tests for User Story 1

- [X] T047 [P] [US1] Create validation tests in `tests/DeveloperLandingBackend.Tests/ContactRequestValidatorTests.cs`; Acceptance: covers required fields, name length, email format, phone format, and comment length.
- [X] T048 [P] [US1] Create rate-limit tests in `tests/DeveloperLandingBackend.Tests/RateLimitServiceTests.cs`; Acceptance: covers allowed request, rejected request, and window reset.
- [X] T049 [P] [US1] Create contact workflow tests in `tests/DeveloperLandingBackend.Tests/ContactServiceTests.cs`; Acceptance: verifies order validation, rate limit, AI analysis, email sending, metrics update, response.

### Implementation for User Story 1

- [X] T050 [P] [US1] Create request DTO `ContactRequestDto` in `src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactRequestDto.cs`; Acceptance: fields match `openapi.yaml` and no domain persistence model is exposed.
- [X] T051 [P] [US1] Create response DTO `ContactResponseDto` in `src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactResponseDto.cs`; Acceptance: contains accepted status, message, classification, sentiment, draft response, and AI fallback flag for successful email delivery only.
- [X] T052 [P] [US1] Create validation DTO mapping helpers in `src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactDtoMapper.cs`; Acceptance: maps `ContactRequestDto` to `ContactRequest` with received timestamp and request identity input.
- [X] T053 [US1] Implement FluentValidation rules in `src/DeveloperLandingBackend.Application/Contacts/Validators/ContactRequestDtoValidator.cs`; Acceptance: enforces name 2-100, valid phone, valid email, and comment 10-2000.
- [X] T054 [P] [US1] Implement file serialization helper in `src/DeveloperLandingBackend.Infrastructure/Serialization/JsonFileStore.cs`; Acceptance: uses `System.Text.Json`, initializes missing files, and handles empty/corrupt files safely.
- [X] T055 [US1] Implement file-based rate-limit repository in `src/DeveloperLandingBackend.Infrastructure/RateLimiting/FileRateLimitRepository.cs`; Acceptance: reads and writes `rate-limit.json` via configured path.
- [X] T056 [US1] Implement `RateLimitService` in `src/DeveloperLandingBackend.Application/Contacts/Services/RateLimitService.cs`; Acceptance: returns allowed/rejected decisions using configured window and max requests.
- [X] T057 [US1] Implement file-based metrics repository in `src/DeveloperLandingBackend.Infrastructure/Metrics/FileMetricsRepository.cs`; Acceptance: reads and writes aggregate `metrics.json` with no personal contact data.
- [X] T058 [US1] Implement `MetricsService` in `src/DeveloperLandingBackend.Application/Metrics/MetricsService.cs`; Acceptance: increments validation, rate-limit, accepted, AI fallback, email, classification, and sentiment counters.
- [X] T059 [US1] Implement SMTP `EmailService` in `src/DeveloperLandingBackend.Infrastructure/Email/SmtpEmailService.cs`; Acceptance: sends accepted contact data and AI result to configured recipient and returns safe success/failure result for `ContactService` to map email delivery failure to HTTP 500 `ErrorResponseDto`.
- [X] T060 [US1] Implement OpenAI prompt builder in `src/DeveloperLandingBackend.Infrastructure/Ai/OpenAiPromptBuilder.cs`; Acceptance: prompt requests classification, sentiment, and short draft response using allowed enum values only.
- [X] T061 [US1] Implement OpenAI HttpClient integration in `src/DeveloperLandingBackend.Infrastructure/Ai/OpenAiAnalysisService.cs`; Acceptance: uses configured endpoint, model, API key, timeout, and parses provider result into `AiAnalysisResult`.
- [X] T062 [US1] Implement AI graceful fallback in `src/DeveloperLandingBackend.Infrastructure/Ai/OpenAiAnalysisService.cs`; Acceptance: missing config, timeout, provider error, quota error, and parse error return fallback `other`, `neutral`, generic draft, and `usedFallback=true`.
- [X] T063 [US1] Implement `ContactService` orchestration in `src/DeveloperLandingBackend.Application/Contacts/Services/ContactService.cs`; Acceptance: preserves request flow validation -> rate limit -> AI analysis -> email sending -> metrics update -> response, maps email delivery failure to safe error result, and does not treat AI fallback as failure.
- [X] T064 [US1] Implement `ContactController` in `src/DeveloperLandingBackend.Api/Controllers/ContactController.cs`; Acceptance: controller only binds request, passes request identity to `IContactService`, maps success to HTTP 200, validation to HTTP 400, rate limit to HTTP 429, email delivery failure/unexpected errors to HTTP 500, and contains no business logic.
- [X] T065 [US1] Add Swagger annotations or response metadata for contact endpoint in `src/DeveloperLandingBackend.Api/Controllers/ContactController.cs`; Acceptance: documents 200 as contact accepted and email delivery succeeded, 400 validation failure, 429 rate limit exceeded, and 500 unexpected error or email delivery failure consistent with `contracts/openapi.yaml`.
- [X] T066 [US1] Register contact workflow dependencies in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: DI resolves controller, validator, services, repositories, HttpClient, and SMTP sender.
- [X] T067 [US1] Add request-flow logging events in `src/DeveloperLandingBackend.Application/Contacts/Services/ContactService.cs`; Acceptance: logs validation failure, rate-limit rejection, AI fallback, email outcome, metrics update, and final response without secrets.

**Checkpoint**: US1 is complete when a valid `POST /api/contact` follows the required flow, invalid input stops before downstream processing, rate-limited input returns 429, and controllers contain no business logic.

---

## Phase 4: User Story 2 - Review Lead Quality and Service Status (Priority: P2)

**Goal**: The developer can check service health and aggregate metrics without submitting a contact request.

**Independent Test**: Call `GET /api/health` and `GET /api/metrics`; verify health readiness and aggregate counters without personal contact data.

### Tests for User Story 2

- [ ] T068 [P] [US2] Create metrics tests in `tests/DeveloperLandingBackend.Tests/MetricsServiceTests.cs`; Acceptance: counters increment correctly and snapshot contains no personal contact data.
- [ ] T069 [P] [US2] Create health response tests in `tests/DeveloperLandingBackend.Tests/HealthServiceTests.cs`; Acceptance: reports healthy, degraded, and unhealthy states based on storage/email/AI readiness.

### Implementation for User Story 2

- [ ] T070 [P] [US2] Create DTO `MetricsResponseDto` in `src/DeveloperLandingBackend.Application/Metrics/Dtos/MetricsResponseDto.cs`; Acceptance: shape matches `contracts/openapi.yaml`.
- [ ] T071 [P] [US2] Create DTO `HealthResponseDto` in `src/DeveloperLandingBackend.Application/Health/Dtos/HealthResponseDto.cs`; Acceptance: shape matches `contracts/openapi.yaml`.
- [ ] T072 [US2] Implement metrics query method in `src/DeveloperLandingBackend.Application/Metrics/MetricsService.cs`; Acceptance: returns aggregate counters only.
- [ ] T073 [US2] Implement health service in `src/DeveloperLandingBackend.Application/Health/HealthService.cs`; Acceptance: reports storage readiness, email configuration readiness, AI configuration readiness, and fallback availability.
- [ ] T074 [US2] Create health abstraction in `src/DeveloperLandingBackend.Application/Abstractions/IHealthService.cs`; Acceptance: controller can retrieve health without accessing infrastructure directly.
- [ ] T075 [US2] Implement `HealthController` in `src/DeveloperLandingBackend.Api/Controllers/HealthController.cs`; Acceptance: controller delegates to `IHealthService` and contains no readiness logic.
- [ ] T076 [US2] Implement `MetricsController` in `src/DeveloperLandingBackend.Api/Controllers/MetricsController.cs`; Acceptance: controller delegates to `IMetricsService` and exposes no personal contact data.
- [ ] T077 [US2] Add health-only Swagger response metadata in `src/DeveloperLandingBackend.Api/Controllers/HealthController.cs`; Acceptance: health OpenAPI response matches `contracts/openapi.yaml` and no metrics metadata is added to `HealthController`.
- [ ] T078 [US2] Add Swagger response metadata for metrics in `src/DeveloperLandingBackend.Api/Controllers/MetricsController.cs`; Acceptance: metrics OpenAPI response matches `contracts/openapi.yaml`.
- [ ] T079 [US2] Register health and metrics query dependencies in `src/DeveloperLandingBackend.Api/Program.cs`; Acceptance: DI resolves health and metrics controllers.

**Checkpoint**: US2 is complete when health and metrics endpoints work independently, metrics expose only aggregate data, and controller logic remains thin.

---

## Phase 5: User Story 3 - Continue Without AI Provider (Priority: P3)

**Goal**: Contact delivery continues when OpenAI is missing, unavailable, slow, or returns invalid data.

**Independent Test**: Disable or break OpenAI configuration, submit a valid contact request, and verify fallback analysis, email delivery attempt, metrics update, and safe response.

### Tests for User Story 3

- [ ] T080 [P] [US3] Create AI fallback tests in `tests/DeveloperLandingBackend.Tests/OpenAiAnalysisServiceTests.cs`; Acceptance: missing API key, timeout, provider error, quota error, and parse error return fallback results.
- [ ] T081 [P] [US3] Create contact fallback integration tests in `tests/DeveloperLandingBackend.Tests/ContactAiFallbackWorkflowTests.cs`; Acceptance: contact flow continues through email and metrics when AI fallback is used.

### Implementation for User Story 3

- [ ] T082 [US3] Harden OpenAI response parsing in `src/DeveloperLandingBackend.Infrastructure/Ai/OpenAiAnalysisService.cs`; Acceptance: invalid JSON, missing fields, or unknown enum values trigger fallback without throwing to the controller.
- [ ] T083 [US3] Add AI fallback metrics recording in `src/DeveloperLandingBackend.Application/Contacts/Services/ContactService.cs`; Acceptance: fallback increments `aiFallbacks` and classification/sentiment counters.
- [ ] T084 [US3] Add AI fallback log events in `src/DeveloperLandingBackend.Infrastructure/Ai/OpenAiAnalysisService.cs`; Acceptance: logs reason category without API key, prompt secrets, or provider internals.
- [ ] T085 [US3] Surface AI fallback flag in `src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactResponseDto.cs`; Acceptance: response indicates fallback use while preserving a user-safe message.
- [ ] T086 [US3] Include AI readiness in health response in `src/DeveloperLandingBackend.Application/Health/HealthService.cs`; Acceptance: missing OpenAI configuration reports degraded readiness but fallback available.

**Checkpoint**: US3 is complete when all tested AI failure modes produce fallback analysis and never break contact delivery.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Documentation, examples, final validation, and optional test coverage.

- [ ] T087 [P] Add README setup instructions in `README.md`; Acceptance: documents .NET 8 prerequisites, restore/build/run, user secrets/environment variables, and no committed secrets.
- [ ] T088 [P] Add README architecture section in `README.md`; Acceptance: explains Api, Application, Infrastructure, Domain, Tests, and no business logic in controllers.
- [ ] T089 [P] Add README API examples in `README.md`; Acceptance: includes curl examples for `POST /api/contact`, `GET /api/health`, and `GET /api/metrics`.
- [ ] T090 [P] Add README AI prompt and fallback explanation in `README.md`; Acceptance: documents classification values, sentiment values, draft response, provider failure handling, and fallback defaults.
- [ ] T091 [P] Add README AI-assisted work section in `README.md`; Acceptance: states how AI was used or can be used in the project without exposing secrets.
- [ ] T092 [P] Add quickstart curl examples to `specs/001-developer-landing-api/quickstart.md`; Acceptance: includes curl versions of contact, health, and metrics examples.
- [ ] T093 Validate generated Swagger against `specs/001-developer-landing-api/contracts/openapi.yaml`; Acceptance: endpoint paths, DTO fields, enum values, and status codes are aligned.
- [ ] T094 Run secret scan review for `src/DeveloperLandingBackend.Api/appsettings.json`, `src/DeveloperLandingBackend.Api/appsettings.Development.json`, `.env.example`, and `README.md`; Acceptance: no real SMTP or OpenAI secrets are present.
- [ ] T095 Run controller logic review for `src/DeveloperLandingBackend.Api/Controllers/`; Acceptance: controllers only bind, delegate, and map responses.
- [ ] T096 Run quickstart validation from `specs/001-developer-landing-api/quickstart.md`; Acceptance: restore, build, run, contact, health, metrics, and AI fallback checks are executable.
- [ ] T097 Add contact workflow timing validation in `tests/DeveloperLandingBackend.Tests/ContactWorkflowTimingTests.cs`; Acceptance: unit/service-level test uses stubbed SMTP and OpenAI dependencies, does not use `WebApplicationFactory`, and verifies a valid contact workflow completes within 5 seconds under normal local conditions.
- [ ] T098 Run test suite with `dotnet test DeveloperLandingBackend.sln`; Acceptance: validation, rate limiting, AI fallback, metrics, workflow, and timing tests pass or any skipped tests are documented as time-permitted.
- [ ] T099 Run final build with `dotnet build DeveloperLandingBackend.sln`; Acceptance: all projects compile without warnings that indicate broken references or missing dependencies.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Start immediately.
- **Foundational (Phase 2)**: Depends on Setup; blocks all user stories.
- **User Story 1 (Phase 3)**: Depends on Foundational and is MVP.
- **User Story 2 (Phase 4)**: Depends on Foundational; can be developed after shared metrics/health contracts exist, and validates better after US1 increments metrics.
- **User Story 3 (Phase 5)**: Depends on US1 OpenAI integration and contact workflow.
- **Polish (Phase 6)**: Depends on target user stories being implemented.

### User Story Dependencies

- **US1**: No dependency on other stories after foundational tasks.
- **US2**: Can expose health independently; metrics endpoint is most meaningful after US1 counters exist.
- **US3**: Extends US1 AI behavior and fallback resilience.

### Within Each User Story

- Tests before implementation where included.
- Domain and DTO models before validators.
- Validators before application services.
- Application services before infrastructure wiring into controllers.
- Controllers delegate only; business logic stays in Application or Infrastructure.

### Parallel Opportunities

- T024-T029 can run in parallel after domain models are created.
- T032-T036 can run in parallel after project setup.
- T047-T049 can run in parallel before US1 implementation.
- T050-T052 can run in parallel before validation and service implementation.
- T067-T068 can run in parallel before US2 implementation.
- T069-T070 can run in parallel before health and metrics controller work.
- T079-T080 can run in parallel before US3 hardening.
- T086-T091 can run in parallel during polish.

---

## Parallel Example: User Story 1

```text
Task: T047 Create validation tests in tests/DeveloperLandingBackend.Tests/ContactRequestValidatorTests.cs
Task: T048 Create rate-limit tests in tests/DeveloperLandingBackend.Tests/RateLimitServiceTests.cs
Task: T049 Create contact workflow tests in tests/DeveloperLandingBackend.Tests/ContactServiceTests.cs

Task: T050 Create ContactRequestDto in src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactRequestDto.cs
Task: T051 Create ContactResponseDto in src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactResponseDto.cs
Task: T052 Create ContactDtoMapper in src/DeveloperLandingBackend.Application/Contacts/Dtos/ContactDtoMapper.cs
```

## Parallel Example: User Story 2

```text
Task: T068 Create metrics tests in tests/DeveloperLandingBackend.Tests/MetricsServiceTests.cs
Task: T069 Create health response tests in tests/DeveloperLandingBackend.Tests/HealthServiceTests.cs

Task: T070 Create MetricsResponseDto in src/DeveloperLandingBackend.Application/Metrics/Dtos/MetricsResponseDto.cs
Task: T071 Create HealthResponseDto in src/DeveloperLandingBackend.Application/Health/Dtos/HealthResponseDto.cs
```

## Parallel Example: User Story 3

```text
Task: T080 Create AI fallback tests in tests/DeveloperLandingBackend.Tests/OpenAiAnalysisServiceTests.cs
Task: T081 Create contact fallback integration tests in tests/DeveloperLandingBackend.Tests/ContactAiFallbackWorkflowTests.cs
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 and Phase 2.
2. Complete Phase 3 for `POST /api/contact`.
3. Validate contact success, validation failure, rate-limit rejection, AI analysis/fallback, email delivery, metrics update, and response.
4. Stop and demo MVP before adding health/metrics visibility and extra AI hardening.

### Incremental Delivery

1. Foundation: four-project .NET solution, config, logging, Swagger, middleware, abstractions.
2. US1: contact workflow with all required processing steps.
3. US2: health and metrics visibility.
4. US3: explicit AI fallback hardening.
5. Polish: README, examples, final build/test/secret/controller review.

### Quality Gates

- No business logic in controllers.
- No secrets in committed files.
- Required flow preserved: validation -> rate limit -> AI analysis -> email sending -> metrics update -> response.
- File-backed `metrics.json` and `rate-limit.json` are accessed only through infrastructure repositories.
- Swagger/OpenAPI, Serilog file logging, CORS from configuration, global exception middleware, and README are complete.

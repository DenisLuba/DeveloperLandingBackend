# Feature Specification: Developer Landing Backend API

**Feature Branch**: `001-developer-landing-api`

**Created**: 2026-06-20

**Status**: Draft

**Input**: User description: "Разработать backend-сервис на C# ASP.NET Core Web API для лендинг-презентации разработчика. Endpoint: POST /api/contact. Поля: name required 2-100 chars, phone required valid phone format, email required valid email, comment required 10-2000 chars. Flow: request -> validation -> rate limit -> AI analysis -> email sending -> metrics update -> response. AI: classify request type job_offer, project_request, question, spam, other; detect sentiment positive, neutral, negative; generate short draft response; graceful fallback if OpenAI unavailable. Endpoints: GET /api/health, GET /api/metrics. Infrastructure: ASP.NET Core Web API, Swagger/OpenAPI, Serilog file logging, global exception handler, CORS, FluentValidation, file-based metrics.json, file-based rate-limit.json, SMTP email sending, README with setup, architecture, API examples and AI usage explanation."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Submit Contact Request (Priority: P1)

A visitor on the developer landing page submits their name, phone, email, and message so
the developer receives a structured contact request and the visitor gets a clear result.

**Why this priority**: This is the core business interaction of the landing page; without it,
the service does not capture leads or enable follow-up.

**Independent Test**: Submit a valid contact request and verify that it is accepted, analyzed,
sent to the configured recipient, counted in metrics, and returns a success response.

**Acceptance Scenarios**:

1. **Given** a visitor provides a valid name, phone, email, and comment, **When** they submit
   the contact form, **Then** the system accepts the request, applies the processing flow,
   and returns a success response.
2. **Given** a visitor submits invalid or missing contact data, **When** the request is
   processed, **Then** the system rejects it before rate limiting, AI analysis, email sending,
   or metrics success counting.
3. **Given** a visitor sends too many contact requests in the configured time window,
   **When** another request is submitted, **Then** the system rejects it with a rate-limit
   response and records the rejected attempt.

---

### User Story 2 - Review Lead Quality and Service Status (Priority: P2)

The developer checks whether the contact service is healthy and reviews aggregate contact
metrics to understand request volume and quality.

**Why this priority**: Operational visibility is necessary to trust the contact form after it
is deployed and to evaluate whether landing-page traffic generates useful inquiries.

**Independent Test**: Call the health and metrics endpoints and verify that health status and
aggregate counters are returned without submitting a new contact request.

**Acceptance Scenarios**:

1. **Given** the service is running, **When** the health endpoint is requested, **Then** the
   system returns a healthy status and basic dependency readiness.
2. **Given** contact requests have been processed, **When** the metrics endpoint is requested,
   **Then** the system returns aggregate counts for accepted requests, validation failures,
   rate-limited requests, AI outcomes, email outcomes, and request classifications.

---

### User Story 3 - Continue Without AI Provider (Priority: P3)

The developer receives contact requests even when AI analysis is temporarily unavailable or
not configured.

**Why this priority**: AI analysis improves triage, but contact delivery must remain reliable
when the provider is missing, slow, or failing.

**Independent Test**: Disable or simulate failure of the AI provider, submit a valid contact
request, and verify that the request is still accepted, emailed, counted, and marked with a
fallback AI result.

**Acceptance Scenarios**:

1. **Given** AI analysis is unavailable, **When** a valid contact request is submitted,
   **Then** the system continues processing with fallback classification, fallback sentiment,
   and a fallback draft response.
2. **Given** AI analysis times out or returns an error, **When** the contact request is
   processed, **Then** the system records the fallback condition and does not expose provider
   details to the visitor.

---

### Edge Cases

- Name shorter than 2 characters or longer than 100 characters is rejected.
- Phone value is missing or does not match an accepted phone format.
- Email value is missing or does not match an accepted email format.
- Comment shorter than 10 characters or longer than 2000 characters is rejected.
- Spam-like contact content is accepted only when validation and rate limits pass, then
  classified as spam by analysis or fallback rules.
- Email delivery fails after validation and analysis; the system returns a safe server error
  response, counts the failure, and does not expose SMTP details.
- Metrics storage is missing, empty, or unreadable; the system initializes or reports a safe
  metrics state without crashing.
- Rate-limit storage is missing, empty, or unreadable; the system initializes or reports a
  safe rate-limit state without accepting unlimited traffic.
- Unexpected failures return safe error responses and are recorded for diagnosis.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST expose a contact submission capability for name, phone, email,
  and comment.
- **FR-002**: The system MUST require `name` and accept only values from 2 to 100 characters.
- **FR-003**: The system MUST require `phone` and accept only valid phone-format values.
- **FR-004**: The system MUST require `email` and accept only valid email-format values.
- **FR-005**: The system MUST require `comment` and accept only values from 10 to 2000
  characters.
- **FR-006**: The system MUST process contact submissions in this order: request receipt,
  validation, rate-limit decision, AI analysis, email delivery, metrics update, response.
- **FR-007**: The system MUST NOT perform rate limiting, AI analysis, email delivery, or
  successful metrics updates for requests that fail validation.
- **FR-008**: The system MUST rate-limit contact submissions using request identity data
  available to the service and return a clear rate-limit response when the limit is exceeded.
- **FR-009**: The system MUST analyze valid, non-limited contact requests and classify each as
  one of `job_offer`, `project_request`, `question`, `spam`, or `other`.
- **FR-010**: The system MUST detect sentiment for analyzed requests as `positive`, `neutral`,
  or `negative`.
- **FR-011**: The system MUST generate a short draft response for each analyzed request.
- **FR-012**: The system MUST provide graceful AI fallback results when the AI provider is
  unavailable, unconfigured, times out, or returns an error.
- **FR-013**: The system MUST send accepted contact requests by email with the submitted
  contact fields and AI analysis result included for the recipient.
- **FR-014**: The system MUST update aggregate metrics for accepted requests, validation
  failures, rate-limited requests, AI fallback usage, email successes, email failures,
  classifications, and sentiments.
- **FR-015**: The system MUST expose a health status capability that reports whether the
  service is available for contact processing.
- **FR-016**: The system MUST expose a metrics reporting capability with aggregate counters
  and no visitor personal contact details.
- **FR-017**: API endpoints MUST define request and response DTOs with validation outcomes.
- **FR-018**: API behavior MUST be represented in Swagger/OpenAPI with expected response codes.
- **FR-019**: Configuration values and secrets MUST come from environment variables, user
  secrets, or an equivalent secret store.
- **FR-020**: The system MUST write operational logs to files and include validation,
  rate-limit, AI fallback, email, metrics, and unexpected error events.
- **FR-021**: The system MUST handle unexpected errors through a global error response pattern
  that avoids exposing secrets or provider internals.
- **FR-022**: The system MUST support cross-origin browser requests from configured landing
  page origins.
- **FR-023**: The system MUST persist metrics in a file named `metrics.json`.
- **FR-024**: The system MUST persist rate-limit state in a file named `rate-limit.json`.
- **FR-025**: The project MUST include README documentation covering setup, architecture, API
  examples, and AI usage and fallback behavior.

### Key Entities *(include if feature involves data)*

- **ContactRequest**: Visitor-submitted contact data containing name, phone, email, and
  comment, plus request metadata used for validation, rate limiting, and processing.
- **ValidationResult**: Outcome of validating contact fields, including field-specific errors
  returned to callers when the request is invalid.
- **RateLimitRecord**: Stored request identity and timing data used to decide whether a
  contact submission is allowed or rejected.
- **AIAnalysisResult**: Classification, sentiment, draft response, provider status, and
  fallback indicator for a processed request.
- **EmailDeliveryResult**: Delivery outcome for the notification email, including success or
  failure category without exposing credentials.
- **MetricsSnapshot**: Aggregate counters for contact processing outcomes, classifications,
  sentiments, AI fallback usage, and email delivery.

### API Contracts *(mandatory for backend features)*

- **Endpoint**: `POST /api/contact`
- **Request DTO**: `ContactRequestDto` with `name`, `phone`, `email`, and `comment`
- **Response DTO**: `ContactResponseDto` with accepted status, request classification,
  sentiment, draft response, AI fallback flag, and user-safe message for successful email
  delivery only; email delivery failure returns `ErrorResponseDto` with HTTP 500
- **Validation**: Required fields; name 2-100 characters; valid phone format; valid email;
  comment 10-2000 characters; invalid requests return field-level validation errors
- **OpenAI Fallback**: If AI is unavailable, use classification `other`, sentiment `neutral`,
  a generic short draft response, and mark the response and metrics as fallback-based; AI
  fallback does not cause HTTP 500

- **Endpoint**: `GET /api/health`
- **Request DTO**: none
- **Response DTO**: `HealthResponseDto` with service status and readiness summary
- **Validation**: none
- **OpenAI Fallback**: Report AI readiness as unavailable when not configured, without making
  the whole service unhealthy if contact fallback can still operate

- **Endpoint**: `GET /api/metrics`
- **Request DTO**: none
- **Response DTO**: `MetricsResponseDto` with aggregate counters only
- **Validation**: none
- **OpenAI Fallback**: Include AI fallback counters when available

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: At least 95% of valid contact submissions return a clear accepted or delivery
  failure result within 5 seconds under normal single-user landing-page traffic.
- **SC-002**: 100% of invalid contact submissions return field-specific validation feedback
  and do not trigger downstream processing.
- **SC-003**: 100% of contact submissions made while over the rate limit return a clear
  rate-limit result and are counted separately from accepted contacts.
- **SC-004**: Contact submissions continue to complete with fallback analysis when the AI
  provider is unavailable in 100% of tested fallback scenarios.
- **SC-005**: Metrics totals match the number and outcome of submitted test requests across
  accepted, invalid, rate-limited, AI fallback, and email delivery categories.
- **SC-006**: A developer can configure and run the service from README instructions and
  successfully exercise all documented examples within 15 minutes.

## Assumptions

- The only public write operation in scope is contact submission; health and metrics are
  read-only.
- Metrics returned by the service contain aggregate counts only and do not expose names,
  phone numbers, emails, or comments.
- The default AI fallback classification is `other`, default sentiment is `neutral`, and the
  fallback draft response is a generic polite acknowledgement.
- Rate limiting uses request identity available to the backend, such as remote address and
  submitted contact fields, with exact thresholds to be selected during planning.
- Email is sent to a single configured recipient or recipient list owned by the developer.
- README examples are expected to cover successful contact submission, validation failure,
  rate limiting, health, metrics, and AI fallback behavior.

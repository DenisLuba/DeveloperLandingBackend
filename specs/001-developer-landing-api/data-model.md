# Data Model: Developer Landing Backend API

## ContactRequest

**Purpose**: Represents a visitor contact submission after request binding.

**Fields**:
- `name` string, required, 2-100 characters
- `phone` string, required, valid phone format
- `email` string, required, valid email format
- `comment` string, required, 10-2000 characters
- `receivedAtUtc` datetime, assigned by service
- `requestIdentity` string, derived from available request identity data for rate limiting

**Relationships**:
- Produces a `ValidationResult`
- If valid and allowed, produces `AIAnalysisResult`, `EmailDeliveryResult`, and metrics updates

## ValidationResult

**Purpose**: Describes field-level validation outcome for a contact submission.

**Fields**:
- `isValid` boolean
- `errors` array of `ValidationError`

**ValidationError Fields**:
- `field` string
- `code` string
- `message` string

**State Rules**:
- Invalid requests stop before rate limiting, AI analysis, email sending, and accepted metrics

## RateLimitRecord

**Purpose**: Tracks recent contact attempts for a request identity.

**Fields**:
- `identity` string
- `attempts` array of UTC timestamps
- `lastRejectedAtUtc` datetime, nullable

**Persistence**:
- Stored in `rate-limit.json`
- Repository initializes missing storage and handles empty/corrupt state safely

**State Rules**:
- Allowed request proceeds to AI analysis
- Rejected request returns a rate-limit response and increments rate-limit metrics

## AIAnalysisResult

**Purpose**: Triage metadata for a valid, non-limited contact request.

**Fields**:
- `classification` enum: `job_offer`, `project_request`, `question`, `spam`, `other`
- `sentiment` enum: `positive`, `neutral`, `negative`
- `draftResponse` string
- `usedFallback` boolean
- `providerStatus` enum: `completed`, `not_configured`, `timeout`, `provider_error`, `parse_error`

**State Rules**:
- Provider success sets `usedFallback` to false
- Missing config, timeout, provider error, quota error, or parse error sets fallback:
  classification `other`, sentiment `neutral`, generic draft response

## EmailDeliveryResult

**Purpose**: Captures notification email delivery outcome.

**Fields**:
- `success` boolean
- `status` enum: `sent`, `configuration_missing`, `smtp_error`, `unexpected_error`
- `messageId` string, nullable
- `errorCategory` string, nullable and safe for client/log use

**State Rules**:
- Success increments email success metrics
- Failure increments email failure metrics and returns a safe delivery failure response

## MetricsSnapshot

**Purpose**: Aggregate operational counters exposed by metrics endpoint.

**Fields**:
- `acceptedRequests` number
- `validationFailures` number
- `rateLimitedRequests` number
- `aiFallbacks` number
- `emailSuccesses` number
- `emailFailures` number
- `classifications` object keyed by classification enum
- `sentiments` object keyed by sentiment enum
- `lastUpdatedUtc` datetime

**Persistence**:
- Stored in `metrics.json`
- Contains aggregate counters only; no visitor names, phones, emails, or comments

## HealthStatus

**Purpose**: Reports service readiness for operational checks.

**Fields**:
- `status` enum: `healthy`, `degraded`, `unhealthy`
- `metricsStorage` string
- `rateLimitStorage` string
- `emailConfigured` boolean
- `aiConfigured` boolean
- `fallbackAvailable` boolean

**State Rules**:
- AI not configured may be `degraded` while contact fallback remains available
- File storage unavailable may make the service unhealthy for contact processing

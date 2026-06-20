# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]

**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# / ASP.NET Core Web API [version or NEEDS CLARIFICATION]

**Primary Dependencies**: ASP.NET Core, Serilog, Swagger/OpenAPI [plus feature dependencies]

**Storage**: [if applicable, e.g., PostgreSQL, CoreData, files or N/A]

**Testing**: [e.g., dotnet test, xUnit/NUnit/MSTest or NEEDS CLARIFICATION]

**Target Platform**: Backend Web API runtime [deployment target or NEEDS CLARIFICATION]

**Project Type**: Backend web service

**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]

**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]

**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Backend-first: Does the plan prioritize ASP.NET Core Web API behavior before any client/UI work?
- Layering: Are responsibilities assigned to Controllers -> Application Services -> Infrastructure
  Repositories/Handlers, with business logic kept out of controllers?
- DTOs/validation: Are request/response DTOs and validation outcomes identified for each endpoint?
- Observability/API docs: Does the plan include Serilog file logging and Swagger/OpenAPI updates?
- Configuration/secrets: Are secrets sourced from environment variables, user secrets, or a secret store?
- OpenAI resilience: If AI is involved, is integration isolated with graceful fallback for missing
  config, provider failures, timeouts, and quota errors?

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
src/
├── [Project].WebApi/              # Controllers, middleware, Swagger, configuration bootstrap
├── [Project].Application/         # Application services, DTOs, validation, interfaces
├── [Project].Infrastructure/      # Repositories, handlers, external integrations, OpenAI client
└── [Project].Domain/              # Domain models/rules when needed

tests/
├── [Project].Application.Tests/
├── [Project].Infrastructure.Tests/
└── [Project].WebApi.Tests/
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |

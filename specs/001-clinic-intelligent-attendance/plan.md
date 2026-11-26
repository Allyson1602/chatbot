# Implementation Plan: Clínica Intelligent Attendance Platform

**Branch**: `001-clinic-intelligent-attendance` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)

## Summary

Build a safety-first clinic attendance platform as a .NET 10 modular monolith.
WhatsApp conversations enter through the API, are persisted in PostgreSQL, and are
processed asynchronously through RabbitMQ with Outbox/Inbox guarantees. Redis is
used only for ephemeral coordination. The Application layer owns anamnesis,
handoff, authorization, AI tool policy, and appointment approval rules. Next.js
provides the staff experience; provider adapters isolate WhatsApp, OpenAI, and
Google Calendar.

## Technical Context

**Language/Version**: C# / .NET 10 LTS
**Primary Dependencies**: ASP.NET Core, EF Core 10, Npgsql, Redis client, RabbitMQ
client, OpenAI SDK/HTTP adapter, WhatsApp Cloud API adapter, Google Calendar adapter,
Next.js, TypeScript, OpenTelemetry, Testcontainers
**Storage**: PostgreSQL 17+ with EF Core 10; Redis for cache/short-lived state
**Messaging**: RabbitMQ with Outbox/Inbox, retries, dead-letter queues, and correlation
**Testing**: xUnit, FluentAssertions, ASP.NET integration testing, Testcontainers,
contract tests, Playwright for admin journeys
**Target Platform**: Containerized Linux services; local development on Windows,
macOS, or Linux
**Project Type**: Web application with API, background worker, and admin web app
**Performance Goals**: p95 inbound webhook acknowledgement under 500 ms; at least 95%
of valid messages visible or handed off within 10 seconds; duplicate side effects zero
in acceptance tests
**Constraints**: LGPD, RBAC, no secrets in logs, mandatory procedure approval, and
safe degradation to human handoff during provider outages
**Scale/Scope**: Initial clinic pilot; design for 100 concurrent staff sessions,
10 inbound messages/second burst, and 1 million audit/events per year

## Constitution Check

*GATE: Must pass before implementation and be rechecked after design.*

- **Safety**: PASS — procedure appointments have a mandatory ProfessionalApproval
  transition and AI side effects pass policy gates.
- **Privacy**: PASS — consent, minimization, RBAC, retention, audit, and subject
  requests are first-class requirements.
- **Test-driven delivery**: PASS — stories include acceptance tests and quality gates.
- **Reliable integration**: PASS — PostgreSQL source of truth, Outbox/Inbox,
  idempotency, correlation, retries, and dead-letter handling are designed.
- **Simplicity**: PASS — modular monolith; no distributed deployment boundary required.

## Project Structure

### Documentation (this feature)

```text
specs/001-clinic-intelligent-attendance/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── api.md
│   ├── events.md
│   └── providers.md
├── checklists/requirements.md
└── tasks.md
```

### Source Code (repository root)

```text
src/
├── Clinic.Domain/
├── Clinic.Application/
├── Clinic.Infrastructure/
├── Clinic.Api/
├── Clinic.Worker/
└── Clinic.Contracts/
tests/
├── Clinic.Domain.Tests/
├── Clinic.Application.Tests/
├── Clinic.Infrastructure.IntegrationTests/
├── Clinic.Api.ContractTests/
└── Clinic.EndToEndTests/
apps/
└── admin/                 # Next.js + TypeScript staff panel
deploy/
├── compose/               # local PostgreSQL, Redis, RabbitMQ
└── k8s/                   # deployment manifests added in deployment phase
docs/
└── operations/
```

**Structure Decision**: The modular monolith keeps domain and application rules
independent from adapters and transports. Contracts are shared explicitly with the
admin panel and worker. Tests mirror risk boundaries.

## Implementation Phases

1. **Foundation**: repository structure, configuration, database, migrations,
   messaging, observability, authentication, RBAC, and test harness.
2. **Safe intake**: WhatsApp webhook, conversation/message persistence, consent,
   anamnesis, intent/policy, handoff, and audit.
3. **Staff operations**: Next.js admin workflows for conversation queues, human
   handling, permissions, and audit views.
4. **Scheduling**: availability, appointment state machine, Calendar adapter,
   Outbox notifications, and mandatory professional approval.
5. **Governance and hardening**: LGPD operations, retention, resilience, provider
   failure tests, performance checks, documentation, and release gates.

## Complexity Tracking

| Complexity | Why needed | Simpler alternative rejected because |
|---|---|---|
| Six .NET projects plus Next.js | Separate clinical rules, async processing, API, contracts, and staff UI | A single project would blur safety boundaries and make adapter testing harder |
| Outbox/Inbox | Prevent duplicate appointments/messages under retries | Direct provider calls cannot guarantee recoverable side effects |

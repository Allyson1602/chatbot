# Research: Clínica Intelligent Attendance Platform

**Date**: 2026-11-26

## Decisions

### .NET 10 modular monolith

- **Decision**: Use ASP.NET Core C# .NET 10 LTS with separate Domain, Application,
  Infrastructure, API, Worker, and Contracts projects.
- **Rationale**: Keeps clinical rules and ports isolated while allowing one deployable
  product and simpler local development. The Worker can scale independently later.
- **Alternatives considered**: Microservices were rejected for the first release
  because they increase operational and consistency complexity before measured need.

### PostgreSQL, Redis, and RabbitMQ

- **Decision**: PostgreSQL with EF Core 10 is authoritative; Redis is limited to
  cache, rate limits, locks, and short-lived state; RabbitMQ carries durable work
  with retries and dead-letter queues.
- **Rationale**: Strong transactions are required for approvals, audit, consent, and
  Outbox/Inbox records, while asynchronous work must be recoverable.
- **Alternatives considered**: Direct synchronous provider calls and a document
  database were rejected because they weaken consistency and retry safety.

### AI and external adapters

- **Decision**: OpenAI tool calling is behind an Application-layer policy service and
  typed tool contracts. WhatsApp and Google Calendar use ports and Infrastructure
  adapters with provider identifiers and idempotency keys.
- **Rationale**: Model output is non-authoritative; every side effect is authorized,
  policy checked, and auditable.
- **Alternatives considered**: Free-form model-driven side effects and provider SDKs
  directly in controllers were rejected due to safety and coupling risks.

### Testing

- **Decision**: Require unit, integration, contract, authorization, provider-failure,
  idempotency, and end-to-end tests. Use xUnit, ASP.NET integration testing,
  Testcontainers, and Playwright.
- **Rationale**: The highest risks are unsafe AI behavior, duplicate side effects,
  authorization errors, and incomplete approval transitions.

# Clínica Intelligent Attendance Constitution
<!-- Sync Impact Report: template scaffold replaced with healthcare-specific governance. -->
<!-- Version change: 0.1.0 -> 1.0.0. Added five mandatory principles, healthcare constraints, workflow gates, and governance. -->

## Core Principles

### I. Safety and Professional Accountability
The platform MUST treat clinical safety as a hard constraint. It MUST never diagnose,
prescribe, authorize, or schedule a procedure appointment without the required
professional approval. Human handoff MUST remain available for uncertainty, risk,
complaints, emergencies, or explicit user request. AI output MUST be advisory and
traceable to the conversation, tools, and approval state.

### II. Privacy and LGPD by Design
Personal and health data MUST be collected only for an explicit purpose, minimized,
classified, encrypted in transit and at rest, and protected by least privilege.
Consent, data-subject requests, retention, deletion/anonymization, and auditability
MUST be represented as explicit product capabilities. Secrets MUST NOT be logged or
committed.

### III. Contract- and Test-Driven Delivery
Every user-facing capability MUST have an unambiguous specification, acceptance
scenarios, and automated tests appropriate to its risk. API contracts, event
schemas, authorization policies, and external-provider failure modes MUST be tested
before production use. No implementation work may bypass an unresolved critical
requirement or a failing quality gate.

### IV. Reliable, Observable Integration
External calls and asynchronous work MUST be idempotent, correlated, retry-safe, and
observable. PostgreSQL state changes and outbound messages MUST use an Outbox/Inbox
approach where applicable. Redis and RabbitMQ are accelerators and transports, not
the source of truth. Failures MUST be recoverable without duplicate appointments,
messages, or approvals.

### V. Simplicity, Traceability, and Reversible Change
The solution MUST remain a modular monolith until measured needs justify another
deployment boundary. Domain rules MUST be kept independent from transport and UI.
Important decisions, migrations, prompt/tool changes, approvals, and operational
events MUST be versioned or auditable. Changes MUST be small, reviewable, and
reversible through documented migration and rollback procedures.

## Mandatory Constraints

The baseline architecture is an ASP.NET Core C# .NET 10 LTS modular monolith with
Domain, Application, Infrastructure, API, Worker, and Contracts projects. PostgreSQL
with EF Core 10 is the system of record; Redis provides cache and short-lived state;
RabbitMQ provides durable asynchronous integration. The admin panel uses Next.js.
The platform integrates with WhatsApp Cloud API, OpenAI tool calling, and Google
Calendar through explicit ports and adapters.

RBAC MUST separate at least administrator, receptionist, clinician, and auditor
capabilities. All privileged actions and clinical approvals MUST be audit logged.
Emergency language MUST route to a safe response and human escalation path.

## Delivery Workflow and Quality Gates

The Spec Kit flow is mandatory for substantive work: constitution, specification,
clarification when needed, plan, requirements checklist, tasks, analysis,
implementation, and convergence. Before implementation, the requirements checklist
and cross-artifact analysis MUST be reviewed. Before release, automated unit,
integration, contract, authorization, provider-failure, and end-to-end tests MUST
pass, and a professional approval scenario MUST be demonstrated.

## Governance
<!-- Example: Constitution supersedes all other practices; Amendments require documentation, approval, migration plan -->

This constitution supersedes local conventions when they conflict with safety,
privacy, or traceability. Amendments require a documented rationale, impact review,
updated version, and refreshed affected specifications/plans/tasks. Versioning uses
semantic versioning: MAJOR for incompatible governance changes, MINOR for new or
materially expanded principles, and PATCH for clarifications. Reviewers MUST verify
constitution compliance for changes involving patient data, AI behavior, messaging,
calendar scheduling, access control, or professional approval. Any exception MUST be
explicitly recorded with scope, risk, owner, expiry, and rollback plan.

**Version**: 1.0.0 | **Ratified**: 2026-11-26 | **Last Amended**: 2026-11-26
<!-- Example: Version: 2.1.1 | Ratified: 2025-06-13 | Last Amended: 2025-07-16 -->

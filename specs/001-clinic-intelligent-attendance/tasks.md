# Tasks: Clínica Intelligent Attendance Platform

**Input**: Design documents from `/specs/001-clinic-intelligent-attendance/`
**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/`
**Tests**: Included because the specification requires unit, integration, contract,
authorization, provider-failure, idempotency, and end-to-end coverage.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Establish the solution, documentation, local dependencies, and quality tooling.

- [X] T001 Create the .NET solution and projects in `src/Clinic.Domain`, `src/Clinic.Application`, `src/Clinic.Infrastructure`, `src/Clinic.Api`, `src/Clinic.Worker`, and `src/Clinic.Contracts`.
- [X] T002 [P] Create test projects in `tests/Clinic.Domain.Tests`, `tests/Clinic.Application.Tests`, `tests/Clinic.Infrastructure.IntegrationTests`, `tests/Clinic.Api.ContractTests`, and `tests/Clinic.EndToEndTests`.
- [ ] T003 [P] Create the Next.js TypeScript admin app in `apps/admin` with linting, formatting, and test scripts.
- [X] T004 [P] Add local PostgreSQL, Redis, and RabbitMQ services in `deploy/compose/docker-compose.yml` with health checks and non-production credentials.
- [ ] T005 [P] Configure repository-level build, formatting, dependency, and secret-scanning checks in `.github/workflows/ci.yml` and `.editorconfig`.

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Complete infrastructure that blocks every user story.

- [X] T006 Define project references and dependency direction in `Clinic.slnx` and each `*.csproj`, keeping Domain independent from transport and provider adapters.
- [ ] T007 [P] Configure strongly typed settings, secret-provider boundaries, environment validation, and problem-details error handling in `src/Clinic.Api` and `src/Clinic.Infrastructure`.
- [ ] T008 [P] Configure EF Core 10, PostgreSQL connection, migrations, concurrency conventions, and base audit fields in `src/Clinic.Infrastructure/Persistence`.
- [ ] T009 [P] Implement Redis and RabbitMQ connection health checks and resilience policies in `src/Clinic.Infrastructure/Integrations`.
- [ ] T010 Implement Outbox and Inbox persistence, unique idempotency constraints, retry metadata, and dead-letter policy in `src/Clinic.Infrastructure/Messaging`.
- [ ] T011 [P] Implement correlation-id middleware, structured logging redaction, metrics, tracing, and health endpoints in `src/Clinic.Api` and `src/Clinic.Infrastructure/Observability`.
- [ ] T012 [P] Implement authentication, RBAC policies for administrator/receptionist/clinician/auditor, and authorization audit hooks in `src/Clinic.Application/Authorization` and `src/Clinic.Api`.
- [ ] T013 [P] Configure test fixtures, disposable PostgreSQL/Redis/RabbitMQ containers, provider fakes, and shared builders in `tests/Shared`.
- [ ] T014 Add baseline domain tests for authorization denial, audit immutability, and procedure-approval invariants in `tests/Clinic.Domain.Tests`.

**Checkpoint**: Foundation is ready; user-story phases may proceed independently.

## Phase 3: User Story 1 - Safe intake and anamnesis (Priority: P1) 🎯 MVP

**Goal**: Receive WhatsApp conversations, collect consent and anamnesis, apply safe AI policy, and escalate when required.

**Independent Test**: A signed webhook creates one conversation; consent and anamnesis are persisted; emergency and uncertainty fixtures create safe handoffs without appointments.

- [ ] T015 [P] [US1] Add Patient, Conversation, Message, Consent, AnamnesisForm, and AnamnesisResponse entities and mappings in `src/Clinic.Domain` and `src/Clinic.Infrastructure/Persistence`.
- [ ] T016 [P] [US1] Add WhatsApp webhook signature validation, normalization, and Inbox ingestion in `src/Clinic.Api/Webhooks/WhatsApp`.
- [X] T017 [US1] Implement idempotent inbound message processing and conversation state transitions in `src/Clinic.Application/AttendanceServices.cs`.
- [ ] T018 [US1] Implement consent capture, versioned anamnesis forms, validation, and provenance in `src/Clinic.Application/Anamnesis`.
- [ ] T019 [US1] Implement AI intent/policy ports and safe tool-call validation in `src/Clinic.Application/AI` and `src/Clinic.Contracts/AI`.
- [ ] T020 [US1] Implement WhatsApp outbound adapter and Outbox consumer with redaction, retry, and delivery status in `src/Clinic.Infrastructure/WhatsApp` and `src/Clinic.Worker`.
- [ ] T021 [US1] Implement emergency, uncertainty, complaint, and explicit-human-request handoff rules in `src/Clinic.Application/Handoffs`.
- [ ] T022 [P] [US1] Add unit tests for anamnesis validation, consent withdrawal, safe tool denial, emergency routing, and conversation transitions in `tests/Clinic.Application.Tests`.
- [ ] T023 [P] [US1] Add WhatsApp webhook contract and duplicate-delivery tests in `tests/Clinic.Api.ContractTests`.
- [ ] T024 [US1] Add end-to-end intake and handoff scenarios in `tests/Clinic.EndToEndTests`.

**Checkpoint**: Intake, anamnesis, safety routing, and human escalation work without scheduling.

## Phase 4: User Story 2 - Staff conversations and human handoff (Priority: P1)

**Goal**: Give authorized staff a Next.js queue to handle conversations and handoffs.

**Independent Test**: Staff can list, filter, claim, reply to, prioritize, and close a handoff; unauthorized actions are rejected and audited.

- [ ] T025 [P] [US2] Add conversation, message, handoff, and audit response contracts in `src/Clinic.Contracts/Conversations`.
- [ ] T026 [US2] Implement authorized conversation queue, claim, reply, priority, and close endpoints in `src/Clinic.Api/Conversations`.
- [ ] T027 [US2] Implement optimistic concurrency and ownership rules in `src/Clinic.Application/Handoffs`.
- [ ] T028 [P] [US2] Build admin authentication shell, role-aware navigation, and conversation queue in `apps/admin/src/app`.
- [ ] T029 [P] [US2] Build conversation detail, handoff claim, reply, close, and priority controls in `apps/admin/src/features/conversations`.
- [ ] T030 [US2] Add API client, correlation handling, typed problem details, and authorization-aware UI behavior in `apps/admin/src/lib`.
- [ ] T031 [P] [US2] Add API authorization and concurrency tests in `tests/Clinic.Api.ContractTests`.
- [ ] T032 [P] [US2] Add Playwright staff handoff journey tests in `tests/Clinic.EndToEndTests/admin`.

**Checkpoint**: Staff can safely take over and resolve conversations independently of scheduling.

## Phase 5: User Story 3 - Scheduling and mandatory professional approval (Priority: P1)

**Goal**: Coordinate availability and appointments while enforcing professional approval for every procedure.

**Independent Test**: A procedure request cannot confirm before clinician approval; after valid approval, one calendar event and one notification are produced despite retries.

- [ ] T033 [P] [US3] Add AppointmentRequest, Appointment, ProfessionalApproval, and scheduling value objects in `src/Clinic.Domain/Scheduling`.
- [ ] T034 [US3] Implement appointment state machine and approval invariant in `src/Clinic.Application/Scheduling`.
- [ ] T035 [US3] Implement clinician approval/rejection endpoints with scope, expiry, and audit evidence in `src/Clinic.Api/Scheduling`.
- [ ] T036 [US3] Implement Google Calendar port, OAuth boundary, availability adapter, and idempotent event commands in `src/Clinic.Infrastructure/GoogleCalendar`.
- [ ] T037 [US3] Implement booking worker, conflict recovery, cancellation/rescheduling, and notification Outbox events in `src/Clinic.Worker/Scheduling`.
- [ ] T038 [P] [US3] Add unit tests for every forbidden procedure transition and approval expiry in `tests/Clinic.Application.Tests/Scheduling`.
- [ ] T039 [P] [US3] Add Calendar provider contract and failure/retry tests in `tests/Clinic.Infrastructure.IntegrationTests/GoogleCalendar`.
- [ ] T040 [US3] Add end-to-end procedure approval, duplicate callback, and duplicate notification scenarios in `tests/Clinic.EndToEndTests/Scheduling`.

**Checkpoint**: No procedure can be confirmed without valid professional approval, including retries.

## Phase 6: User Story 4 - LGPD, RBAC, and audit governance (Priority: P1)

**Goal**: Provide privacy operations and auditable access across patient data and AI activity.

**Independent Test**: Each role is evaluated against protected resources; consent and data-subject workflows produce auditable export/anonymization outcomes.

- [ ] T041 [P] [US4] Implement append-only AuditEvent model, secure metadata references, and query policies in `src/Clinic.Domain/Auditing` and `src/Clinic.Application/Auditing`.
- [ ] T042 [US4] Implement consent withdrawal, retention evaluation, export, correction, and anonymization workflows in `src/Clinic.Application/Privacy`.
- [ ] T043 [US4] Add data-subject request endpoints and administrator-only processing in `src/Clinic.Api/Privacy`.
- [ ] T044 [P] [US4] Add admin audit and privacy-operation views in `apps/admin/src/features/governance`.
- [ ] T045 [P] [US4] Add authorization matrix, redaction, audit immutability, and provider-secret leakage tests in `tests/Clinic.Application.Tests/Governance`.
- [ ] T046 [US4] Add end-to-end RBAC, consent withdrawal, export, and anonymization scenarios in `tests/Clinic.EndToEndTests/Governance`.

**Checkpoint**: Governance controls are demonstrable and traceable across all stories.

## Phase 7: Polish and cross-cutting concerns

- [ ] T047 [P] Document deployment, backups, key rotation, incident response, provider outage playbooks, and approval policy in `docs/operations`.
- [ ] T048 [P] Add performance and burst-load scenarios for webhooks, handoffs, and queue consumers in `tests/Clinic.EndToEndTests/Performance`.
- [ ] T049 [P] Add migration verification, rollback rehearsal, and dead-letter replay procedure in `docs/operations` and `deploy/compose`.
- [ ] T050 Run the Spec Kit quickstart scenarios and record evidence in `specs/001-clinic-intelligent-attendance/quickstart.md`.
- [ ] T051 Run final security, LGPD, constitution, contract, and cross-artifact review before implementation release approval in `docs/release-readiness.md`.

## Dependencies and Execution Order

- Setup (Phase 1) precedes Foundational (Phase 2).
- Foundational (Phase 2) blocks all user stories.
- US1 and the admin UI foundation of US2 may proceed in parallel after Phase 2;
  US2 conversation handling depends on the conversation/message contracts and state
  transitions established by T015–T017.
- US3 depends on the Outbox/Inbox and authorization foundation, but not on completion of US2.
- US4 spans all stories and should be completed before release; its foundational audit pieces begin in Phase 2.
- Polish depends on the desired user stories being complete.

## Parallel Opportunities

- T002–T005 can run in parallel after the solution decision.
- T007–T009, T011–T013 can run in parallel after project structure exists.
- Within US1, T015–T016 and T022–T023 are parallelizable.
- Within US2, T028–T029 and T031–T032 are parallelizable.
- Within US3, T033 and T036 can begin in parallel; test tasks can run alongside contract work.
- Within US4, T041 and T044–T045 can proceed in parallel after foundational authorization.

## Implementation Strategy

### MVP first

1. Complete Phases 1–2.
2. Complete Phase 3 (US1) and validate intake, anamnesis, safe routing, and handoff.
3. Stop for professional and privacy review before adding scheduling.

### Incremental delivery

1. Add US2 for staff operations.
2. Add US3 with the mandatory professional approval gate.
3. Add US4 governance workflows and complete Phase 7 release gates.

All tasks are unchecked, have sequential IDs, include exact paths, and use the
required Spec Kit checklist format. No application code is created by this artifact.

# Feature Specification: Clínica Intelligent Attendance Platform

**Feature Branch**: `001-clinic-intelligent-attendance`
**Created**: 2026-11-26
**Status**: Draft
**Input**: User description: "Create an intelligent clinic-attendance platform with .NET 10, Redis, RabbitMQ, WhatsApp, OpenAI tool calling, Google Calendar, human handoff, anamnesis, RBAC/LGPD, tests, and mandatory professional approval before procedure appointments."

## User Scenarios & Testing

### User Story 1 - Assist patient intake and safe triage (Priority: P1)

As a patient contacting the clinic through WhatsApp, I want to identify my intent,
provide anamnesis information, receive general care guidance or a suggested
specialty/type of attendance, and reach a human when needed, so that I can obtain
safe assistance without mistaking automation for a clinical professional.

**Why this priority**: Safe intake and escalation are the minimum valuable and
risk-critical slice of the platform.

**Independent Test**: Submit a new WhatsApp conversation, complete an anamnesis
questionnaire, simulate a low-risk information request, and simulate an emergency
or uncertain response; verify persisted consent, safe response, audit trail, and
human handoff without creating an appointment.

**Acceptance Scenarios**:

1. **Given** a new patient conversation, **When** the patient consents and answers
   required anamnesis questions, **Then** the platform validates, stores, and shows
   the collected data with its consent and timestamp.
2. **Given** a message with emergency indicators, **When** the assistant classifies
   it, **Then** it gives the configured emergency guidance, does not diagnose or
   schedule, and creates a high-priority human handoff.
3. **Given** an ambiguous or unsupported request, **When** tool calling cannot
   produce a safe answer, **Then** the assistant states its limitation and routes
   the conversation to a human without fabricating information.

### User Story 2 - Manage conversations and human handoff (Priority: P1)

As a receptionist or clinician, I want a Next.js admin panel to view, claim,
prioritize, respond to, and close conversations, so that human care remains
continuous and accountable.

**Why this priority**: Human oversight is a safety control, not an optional
back-office feature.

**Independent Test**: Create a handoff, sign in as receptionist and clinician,
verify RBAC visibility and actions, claim the conversation, send a response, close
it, and inspect the audit events.

**Acceptance Scenarios**:

1. **Given** an open handoff, **When** an authorized user claims it, **Then** the
   conversation owner, status, timestamps, and audit event are updated atomically.
2. **Given** a user without the required role, **When** they attempt a restricted
   conversation or approval action, **Then** the request is denied and the attempt
   is audit logged.
3. **Given** an inbound WhatsApp message during human handling, **When** it is
   received, **Then** it appears once in order and does not cause duplicate replies.

### User Story 3 - Request and approve appointments (Priority: P1)

As a patient and clinic professional, I want appointment options coordinated with
Google Calendar, while procedure appointments require explicit professional approval,
so that scheduling is safe and operationally consistent.

**Why this priority**: Appointment creation is the highest-risk state transition
and must enforce the professional approval gate.

**Independent Test**: Request a consultation and a procedure appointment; verify
that consultation policy follows configuration, while a procedure remains pending
until an authorized professional approves it, then verify calendar booking,
idempotency, notifications, and audit history.

**Acceptance Scenarios**:

1. **Given** a procedure request without professional approval, **When** any actor
   attempts to confirm it, **Then** the platform rejects the transition and records
   the reason.
2. **Given** a clinician-approved procedure with a still-valid slot, **When** the
   system confirms it, **Then** it creates exactly one calendar event and sends a
   confirmation message.
3. **Given** a provider timeout or duplicate callback, **When** the workflow retries,
   **Then** it does not create duplicate appointments or duplicate outbound messages.

### User Story 4 - Govern access, privacy, and audit (Priority: P1)

As a clinic administrator or auditor, I want role-based access, consent and LGPD
controls, retention handling, and traceable AI/tool activity, so that the clinic can
operate lawfully and investigate incidents.

**Why this priority**: Patient data and clinical decisions require governance from
the first production slice.

**Independent Test**: Exercise each role against protected data, record and revoke
consent, request export/deletion handling, inspect audit records, and verify that
secrets and sensitive content are not exposed in ordinary logs.

**Acceptance Scenarios**:

1. **Given** a user role, **When** they access a resource outside its policy, **Then**
   access is denied consistently at the API boundary and the action is auditable.
2. **Given** a patient data-subject request, **When** an authorized administrator
   processes it, **Then** the platform records the legal basis, status, scope, and
   resulting export or anonymization action.
3. **Given** an AI response using a tool, **When** the interaction completes, **Then**
   the model/provider, tool name, correlation id, policy decision, and approval state
   are traceable without storing unnecessary sensitive prompt content.

### Edge Cases

- WhatsApp retries the same webhook or delivers messages out of order.
- Redis is unavailable, RabbitMQ is delayed, or a consumer crashes after side effects.
- Google Calendar returns a conflict, expired token, rate limit, or partial failure.
- A patient withdraws consent during an open conversation or requests deletion while
  an appointment is active.
- A professional approval expires, is revoked, or is issued by a user without the
  required scope.
- The AI provider is unavailable, returns malformed tool arguments, or attempts a
  disallowed tool call.
- The patient reports an emergency, self-harm risk, adverse event, or other content
  requiring configured human escalation.

## Requirements

### Functional Requirements

- **FR-001**: System MUST receive, authenticate, deduplicate, correlate, and persist
  WhatsApp Cloud API webhooks and outbound message status events.
- **FR-002**: System MUST manage conversations, messages, participants, status,
  priority, ownership, and human handoff state.
- **FR-003**: System MUST collect, validate, version, and persist anamnesis responses
  with consent, purpose, timestamps, and provenance.
- **FR-004**: System MUST provide safe intent classification and OpenAI tool calling
  behind an explicit policy layer that can suggest a specialty/type of attendance
  and general care guidance, deny unsafe tools, and route to a human.
- **FR-005**: System MUST never present an AI output as a professional diagnosis,
  prescription, or approval.
- **FR-006**: System MUST create high-priority handoffs for emergency indicators,
  uncertainty, complaints, explicit human requests, and configured safety triggers.
- **FR-007**: System MUST provide a Next.js admin panel for authorized users to list,
  filter, claim, respond to, prioritize, and close conversations.
- **FR-008**: System MUST enforce RBAC for administrator, receptionist, clinician,
  and auditor roles at API and application boundaries. Administrators manage users,
  roles, settings, and integrations; receptionists manage conversation queues and
  non-clinical scheduling operations; clinicians access necessary clinical data,
  triage, and approve procedures; auditors have read-only access to audit records.
- **FR-009**: System MUST support appointment requests, slot availability, status
  transitions, cancellation/rescheduling, and Google Calendar synchronization.
- **FR-010**: System MUST block every procedure appointment until an authorized
  professional records an explicit approval linked to the patient, request, and
  procedure. Confirmation, retries, callbacks, rescheduling, and administrative
  actions MUST also require that approval; there are no exceptions. Approval MUST
  be auditable and bound to the authenticated professional identity.
- **FR-011**: System MUST implement transactional Outbox for durable outbound work
  and Inbox/idempotency handling for inbound events and retried consumers. Provider
  failures MUST not confirm appointments, MUST be logged with correlation, MAY be
  retried up to three times with increasing delay, MUST then enter dead letter for
  manual administrator reprocessing, and MUST route the conversation to a professional.
- **FR-012**: System MUST use PostgreSQL as system of record, Redis for cache or
  short-lived coordination, and RabbitMQ for asynchronous messaging without treating
  cache or queues as authoritative data stores.
- **FR-013**: System MUST provide audit records for authentication, authorization,
  consent, AI/tool calls, handoffs, approvals, appointment changes, and data-subject
  operations.
- **FR-014**: System MUST support LGPD-oriented consent, access/export, correction,
  anonymization/deletion where legally permitted, data minimization, and
  processor/provider traceability. The default retention period is five years, and
  patients may request access, export, correction, anonymization, or deletion subject
  to legal retention obligations.
- **FR-015**: System MUST expose documented versioned API and event contracts for
  the admin panel, worker, WhatsApp, OpenAI, and calendar adapters.
- **FR-016**: System MUST include unit, integration, contract, authorization,
  idempotency, provider-failure, and end-to-end tests for the acceptance scenarios.
- **FR-017**: System MUST emit structured logs, metrics, traces, correlation ids,
  queue health, handoff latency, approval latency, and failed-provider indicators
  without logging secrets or unnecessary health data.
- **FR-018**: System MUST preserve API and event compatibility within a major version;
  breaking changes MUST introduce a new version and migration documentation.

### Key Entities

- **Patient**: Person receiving clinic service; identity, contact, consent links,
  and retention metadata.
- **Conversation**: Channel session with status, priority, assigned staff, and audit.
- **Message**: Inbound/outbound content envelope, provider id, ordering metadata,
  delivery state, and redaction policy.
- **AnamnesisForm / AnamnesisResponse**: Versioned clinical intake definition and
  patient answers with provenance and consent.
- **Handoff**: Human escalation record with trigger, priority, owner, SLA timestamps,
  and resolution.
- **AppointmentRequest / Appointment**: Requested service, slot, status, calendar
  reference, and idempotency key.
- **ProfessionalApproval**: Explicit approval for a procedure, scope, approver,
  decision, expiry, and evidence reference.
- **Consent / DataSubjectRequest**: LGPD legal basis, purpose, state, scope, and
  fulfillment lifecycle.
- **User / Role / Permission**: Admin-panel identity and authorization model.
- **AuditEvent / OutboxMessage / InboxMessage**: Immutable trace and reliable
  integration records.

## Success Criteria

### Measurable Outcomes

- **SC-001**: At least 95% of valid inbound messages are visible in the admin panel
  or routed to a handoff within 10 seconds under the pilot load profile.
- **SC-002**: 100% of procedure appointment confirmation attempts without a valid
  professional approval are rejected in automated tests and staging checks.
- **SC-003**: Duplicate webhook deliveries and consumer retries produce zero duplicate
  appointments and zero duplicate confirmation messages in the test suite.
- **SC-004**: 100% of privileged, approval, consent, AI/tool, and data-subject actions
  have correlation ids and auditable outcomes.
- **SC-005**: A receptionist can find and claim a priority handoff in under 60 seconds
  in usability validation with representative clinic staff.
- **SC-006**: The platform passes all required unit, integration, contract,
  authorization, provider-failure, and end-to-end acceptance tests before release.
- **SC-007**: No production log, ordinary API response, or admin screen exposes a
  provider secret or unredacted health data outside the user's authorized scope.

## Assumptions

- The clinic provides its own WhatsApp Business account, OpenAI account, Google
  Calendar authorization, emergency guidance, roles, retention policy, and approval
  policy before production launch.
- Professional approval policy is configurable by procedure type but cannot be
  disabled for procedure appointments.
- Mobile patient UI is out of scope for the first release; WhatsApp is the patient
  channel and Next.js is the staff channel.
- Deployment, secrets management, backup, and observability environments will be
  supplied by the hosting team and documented in the implementation plan.

# Data Model: Clínica Intelligent Attendance Platform

## Core entities

| Entity | Important fields and constraints | Relationships |
|---|---|---|
| Patient | `Id`, normalized contact, display name, status, timestamps | Has conversations, consents, anamnesis responses, appointments |
| User | `Id`, identity-provider subject, display name, active flag | Has roles and audit events |
| Role/Permission | Stable role and permission keys | Users have roles; policies evaluate permissions and scope |
| Conversation | `Id`, channel, external participant id, status, priority, assigned user, version | Has messages and handoffs |
| Message | `Id`, conversation id, direction, provider message id, sequence, delivery state, correlation id | Belongs to conversation; provider id unique per channel |
| Consent | `Id`, patient id, purpose, legal basis, state, captured/revoked timestamps, version | Patient may have multiple purpose/version records |
| AnamnesisForm / Response | Versioned form, questions, answers, provenance, consent id | Response belongs to patient and form version |
| Handoff | Trigger, priority, status, owner, SLA timestamps, resolution | Belongs to conversation |
| AppointmentRequest / Appointment | Service type, slot, status, idempotency key, calendar reference | Procedure requests require approval |
| ProfessionalApproval | Approver, scope, decision, evidence ref, issued/expiry timestamps | Required for procedure confirmation |
| DataSubjectRequest | Type, scope, status, legal basis, completion timestamp | Belongs to patient; produces audit events |
| AuditEvent | Actor, action, resource, outcome, correlation id, timestamp, metadata ref | Append-only trace |
| OutboxMessage / InboxMessage | Event type, aggregate, attempts, status, message id, processed-at | Reliable integration and idempotency |

## State transitions

### Conversation

`New → Active → WaitingForHuman → InHumanHandling → Closed`; emergency or safety
triggers may move `Active` directly to `WaitingForHuman`.

### Appointment request

`Requested → PendingApproval → Approved → Booking → Confirmed`, with `Rejected`,
`Cancelled`, `Expired`, and `BookingFailed` as terminal or recoverable outcomes.
A procedure may not enter `Approved` or `Booking` without a valid approval.

### Consent

`Pending → Granted → Withdrawn`, with versioned replacement records. Withdrawal
stops new optional processing and triggers configured retention handling.

## Invariants

- Provider message identifiers are unique per channel.
- A procedure confirmation has exactly one current valid approval and immutable history.
- An Outbox record is created in the same transaction as the source change.
- An Inbox consumer is idempotent from the business perspective.
- Audit events are append-only and contain no secrets or unnecessary health data.

# API Contract Outline

Versioned JSON APIs are exposed by `Clinic.Api` under `/api/v1`.

## Conversations

- `GET /conversations?status=&priority=&assignedTo=` — authorized queue query.
- `GET /conversations/{id}` — safe message projection and handoff state.
- `POST /conversations/{id}/claim` — claim with optimistic concurrency.
- `POST /conversations/{id}/messages` — human reply; creates Outbox work.
- `POST /conversations/{id}/handoff` — explicit handoff with reason and priority.
- `POST /conversations/{id}/close` — close with outcome.

## Anamnesis and consent

- `GET /patients/{id}/anamnesis/forms/current`
- `POST /patients/{id}/anamnesis/responses`
- `POST /patients/{id}/consents`
- `POST /patients/{id}/data-subject-requests`

## Scheduling and approval

- `POST /appointment-requests`
- `GET /appointment-requests/{id}/availability`
- `POST /appointment-requests/{id}/approve` — clinician permission required.
- `POST /appointment-requests/{id}/reject`
- `POST /appointment-requests/{id}/confirm` — rejects procedures without approval.
- `POST /appointments/{id}/cancel`

## Webhooks

- `POST /webhooks/whatsapp` — validates signature, acknowledges quickly, persists
  Inbox record, and enqueues processing.
- `POST /webhooks/calendar` — validates provider event and processes idempotently.

All mutating endpoints accept/return a correlation id, use authorization policies,
and return typed problem details without exposing protected health data.

# Event Contract Outline

RabbitMQ messages use an envelope with `messageId`, `eventType`, `version`,
`occurredAt`, `correlationId`, `causationId`, `clinicId`, and `payload`.

## Events

- `conversation.message.received.v1`
- `conversation.handoff.created.v1`
- `conversation.handoff.claimed.v1`
- `appointment.requested.v1`
- `appointment.approval.recorded.v1`
- `appointment.booking.requested.v1`
- `appointment.confirmed.v1`
- `appointment.booking.failed.v1`
- `notification.outbound.requested.v1`
- `data-subject.requested.v1`

Consumers MUST be idempotent, publish failures to a dead-letter queue after bounded
retry, and record Inbox outcome. Breaking schema changes require a new major version.

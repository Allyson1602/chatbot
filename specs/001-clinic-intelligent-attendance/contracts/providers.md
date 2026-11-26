# Provider Contract Outline

## WhatsApp Cloud API

- Verify webhook signature and provider message id.
- Normalize inbound text/media metadata into the internal message contract.
- Send messages through an Outbox worker with provider idempotency and correlation.
- Store delivery status without treating provider state as authoritative domain state.

## OpenAI tool calling

- Send only minimized, policy-approved context.
- Validate structured tool arguments before execution.
- Allow classification, availability lookup, handoff, and draft-response tools;
  deny or gate side-effecting tools according to role, consent, and approval state.
- Persist model/provider/tool/policy outcome metadata for audit.

## Google Calendar

- Use OAuth credentials from secret storage, never source or logs.
- Query availability, create/update/cancel events with an idempotency key, and map
  conflicts, timeouts, and rate limits to recoverable workflow states.

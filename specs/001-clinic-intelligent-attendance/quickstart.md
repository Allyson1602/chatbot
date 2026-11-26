# Quickstart Validation Guide

This guide is for the implementation phase; it contains no application code.

## Prerequisites

- .NET 10 SDK, Node.js LTS, Docker Desktop, and PowerShell.
- Test credentials or mocks for WhatsApp Cloud API, OpenAI, and Google Calendar.
- Local PostgreSQL, Redis, and RabbitMQ from `deploy/compose`.

## Planned local setup

```powershell
dotnet restore
docker compose -f deploy/compose/docker-compose.yml up -d
dotnet ef database update --project src/Clinic.Infrastructure --startup-project src/Clinic.Api
dotnet run --project src/Clinic.Api
dotnet run --project src/Clinic.Worker
Set-Location apps/admin
npm install
npm run dev
```

## Validation scenarios

1. Send a signed WhatsApp webhook fixture; verify one Inbox record, persisted message,
   correlation id, and visible conversation.
2. Complete a versioned anamnesis with consent; verify purpose, timestamp, and audit.
3. Send an emergency fixture; verify safe response, no appointment, and priority handoff.
4. Request a procedure; verify confirmation is rejected before approval, then approve
   as clinician and verify one Calendar event and one outbound message.
5. Replay the same webhook and RabbitMQ message; verify no duplicate side effect.
6. Exercise all roles and a data-subject export/anonymization request; inspect audit.

## Planned verification commands

```powershell
dotnet test
dotnet test tests/Clinic.Infrastructure.IntegrationTests
dotnet test tests/Clinic.Api.ContractTests
npm --prefix apps/admin test
npm --prefix apps/admin run e2e
```

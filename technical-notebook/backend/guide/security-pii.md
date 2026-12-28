# Protect personal data (PII) in logs, telemetry, and AI

This document replaces the article "PII redaction" of EV Care. HRM processes HR data: full names, emails, phone numbers, Citizen IDs, bank account numbers, health records. Under Luật 91/2025/QH15 (Personal Data Protection Law) and Nghị định 356/2025 (its Decree), cited in [business-rules.md](../../../onboarding/docs/requirements/business-rules.md), every place that writes data outside the process must be controlled.

This document contains rules for developers. Legal confirms the legal details (Q-14).

## 1. Which data is sensitive

| Type | Example | Notes |
|---|---|---|
| Identity | full name, national ID (CCCD), passport number | National ID has 12 digits |
| Contact | email, phone number | |
| Financial | bank account number, tax code | |
| Health | health check conclusion | Only the fit/unfit conclusion is stored (BR-DOC-09); no medical details are sent to AI |
| Documents | national ID images, diplomas, CVs | Do not put their content into logs or telemetry |

## 2. Where data can leak

| Place | Existing measures | Remaining work |
|---|---|---|
| Log `ILogger` | Logs do not record request bodies | Review every new log; do not log `command` or `body` |
| Problem Details | No stack traces; a 500 only says "System error" | — |
| OpenTelemetry (trace, log, metric) | `EnableSensitiveData = false` for AI; no emails in spans | No automatic filter in the collector yet |
| AI model | `MaskingChatClient` + `IDataMasker` (regex) | No name dictionary yet, health keywords are not blocked yet (Sprint 4) |
| Redis | Only a temporary cache | Do not cache personal data unless necessary |
| Outbox payload | Rule: ids only | Not implemented, check again when it is written |
| Audit log | Records masked values (`***1234`) | Not implemented (ENT-ONB-001 section 13) |
| Local database | Test data uses fictional names | Do not copy real data to a dev machine |

## 3. Data masker

`RegexDataMasker` (`Platform/HRM.Platform.AI/Masking/RegexDataMasker.cs`):

| Pattern | Result |
|---|---|
| `nam.nguyen@example.vn` | `[EMAIL]` |
| `079202771941` (sequence of 9+ digits) | `[NUMBER]` |
| `+84 966 826 205`, `0966826205` | `[PHONE]` |

Known limits:

- Regex cannot recognize full names. A person’s name in the text is not masked.
- The 9-digit pattern can mask other codes by mistake. This is deliberate: masking too much is better than leaking.
- There is no sample test suite for the masker yet.

Before widening the AI scope, a sample test suite (AI-ONB-002 in the class comment) and a person name dictionary are required.

Principle: **mask before sending, and do not send if masking fails.** The interface `IDataMasker` returns `null` when masking fails; the caller must not send that string (`Shared/HRM.Platform.Abstractions/AI/IDataMasker.cs`).

## 4. Rules for developers

- **Do not log personal data.** Log internal identifiers (`ProcessId`, `PersonId`) and error codes. Do not log emails, full names, or Citizen IDs.
- **Do not put personal data in span names, metric names, or metric labels.** Metric labels with many values explode the number of combinations and expose information.
- **Do not return stack traces to the client.** `HrmExceptionHandler` already handles this; do not add `Results.Problem(detail: ex.ToString())`.
- **Do not put personal data in URLs.** Paths and queries go into access logs and traces.
- **Do not commit real data** to tests, seeds, or documents. Use fictional data (see section 5).
- **Delete by retention period.** Documents of candidates who do not take the job are anonymized or deleted after the retention period (BR-DOC-12, Q-07). The period is not settled; do not choose one yourself.

## 5. Test data

- Names, emails, and Citizen IDs in tests and seeds must be **fictional**. Example: `nam.nguyen@example.vn`, a fake Citizen ID string in the right format.
- Business sample data must follow real workflows (leave, onboarding…) but must not come from real records.
- When you need large test data, generate it with a tool that has a fixed seed (see `tools/api_sync`, section 12.2 of [CLAUDE.md](../../../CLAUDE.md)).

## 6. Secrets

- API keys (`Ai:ApiKey`), passwords, and Qdrant keys are never placed in a committed `appsettings` file.
- Use environment variables or user-secrets on dev machines; environment variables or a secret store for staging.
- The values in `docker-compose.infra.yml` and `launchSettings.json` are defaults for development machines, not secrets. Do not use them in any other environment.
- The simulated headers `X-Dev-User-Id` work only when `ASPNETCORE_ENVIRONMENT=Development`. The application refuses to start if this setting is on in another environment (`HrmAuthenticationExtensions`).

## 7. Check before merging

- Look for emails and long numbers in new logs: `git diff | grep -E "@|[0-9]{9,}"`.
- For a new endpoint: check that error responses do not contain sensitive input values.
- For a new AI integration: check that input goes through `IDataMasker`.

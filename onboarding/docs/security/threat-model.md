# Threat Model — HRM · Onboarding V1

> Design status: TARGET V1 · Implementation status: NOT STARTED (controls are design targets; none is verified yet)

Method: STRIDE per data flow that crosses a trust boundary. Containers come from [C4 Level 2](../architecture/c4/02-container.md); network placement from [arc42 §7](../architecture/arc42/07-deployment-view.md). Security requirements are owned by [non-functional-requirements.md](../requirements/non-functional-requirements.md) (`NFR-SEC-*`, `NFR-PDP-*`, `NFR-AI-*`); this file links to them and does not restate them.

Status: Draft, for review by IT security and Legal (personal data under Luật 91/2025/QH15 — Law on Personal Data Protection).

## 1. Assets

| Asset | Why it matters | Where it lives |
|---|---|---|
| Identity documents (CCCD images, degrees, health certificate, CV) | Sensitive personal data; leak harms the new hire and the company | Object storage (`shared_file_object`), `onb_document*` |
| Extracted identity fields (ID number, bank account, tax code) | Used by C&B and payroll; tampering pays the wrong account | `onb_document_field` |
| Consent records | Legal basis for processing (NFR-PDP-01) | `onb_consent` |
| Execution tickets and asset ledger | Proof of what equipment and access were issued | `tkt_ticket`, `shared_asset_ledger` |
| Temporary portal accounts | Give people outside the company a way in (NFR-SEC-04) | IdP, `sys_user_role` |
| Onboarding mails | Sent outside the company; may be forwarded (NFR-SEC-05) | `onb_mail`, outbox |
| AI prompts and outputs | May contain masked personal data | `shared_ai_suggestion` |
| Audit log | Evidence for HR and Inspection (M4) | `shared_audit_log` (insert only, NFR-AUD-01) |
| Secrets (DB, OIDC, SMTP, OCR/AI keys) | Full system access | Environment / secret store ([arc42 §7.4](../architecture/arc42/07-deployment-view.md)) |

## 2. Trust boundaries

| # | Boundary | Notes |
|---|---|---|
| B1 | Internet ↔ reverse proxy | The new-hire portal is reachable from the Internet; internal pages may be limited to the company network (open in arc42 §7.4) |
| B2 | Reverse proxy ↔ `hrm-api` | TLS ends at the proxy; the API trusts only forwarded headers from the proxy |
| B3 | `hrm-api` ↔ data zone (PostgreSQL, Redis, object storage) | Only `hrm-api` reaches the data zone ([C4 L2](../architecture/c4/02-container.md)) |
| B4 | `hrm-api` ↔ OCR / AI provider | Through the AI Gateway; masking before send (NFR-AI-02) |
| B5 | `hrm-api` ↔ mail / Teams | Outbox dispatcher sends after commit (ADR-026) |
| B6 | Uploaded file ↔ OCR parser | File content is untrusted |

## 3. Threats and controls

| ID | Boundary | STRIDE | Threat | Control | Verified by | Residual risk |
|---|---|---|---|---|---|---|
| T-01 | B1 | Spoofing | Someone guesses or reuses a new hire's temporary portal login | OIDC only; temporary account expires when the official account exists or the case is cancelled (NFR-SEC-04); rate limit on sign-in | `SEC-ONB-004` | Low |
| T-02 | B1 | Spoofing | Forwarded onboarding mail lets a third party open the portal | Mail links carry no personal data and require sign-in (NFR-SEC-05) | `SEC-ONB-005` | Low |
| T-03 | B2 | Information disclosure | Caller reads another person's case or document by changing an id in the URL | Scope filter in every query ([permissions.md §2](../permissions.md#2-data-scopes)); `404` for records outside scope | `SEC-ONB-002` | Low |
| T-04 | B2 | Elevation of privilege | `LINE_MANAGER` or `SUPPORT_STAFF` calls an HR-only endpoint (publish, close, send mail) | `x-roles` enforced by the authorization behavior of the MediatR pipeline; one negative test per endpoint | `SEC-ONB-002` | Low |
| T-05 | B2 | Information disclosure | Line manager sees document images through the case API | `getCase` response for `LINE_MANAGER` and `BUDDY` omits document links ([permissions.md §3](../permissions.md#3-data-that-never-crosses-roles)) | `SEC-ONB-002` | Low |
| T-06 | B2 | Tampering | CSRF on a state-changing call from the SPA | Bearer token in `Authorization` header (not a cookie); `SameSite` on any session cookie; CORS allow-list | API contract tests | Low |
| T-07 | B2 | Tampering | Two HR users edit the same process; one overwrites the other | Optimistic concurrency (`version`, ADR-013) → `409` | Integration test | Low |
| T-08 | B3 | Information disclosure | Direct read of document images from object storage | Private bucket; short-lived signed URLs issued only after the scope check; encryption at rest (NFR-SEC-01) | `SEC-ONB-001` | Low |
| T-09 | B3 | Tampering | SQL injection | EF Core with bound parameters; no SQL built from user input | Code review, static analysis | Low |
| T-10 | B3 | Repudiation | HR Admin denies accepting a document or changing a bank account | Audit row in the same transaction as the change, insert-only table (NFR-AUD-01); OCR value and final value both kept (BR-DOC-03) | `AUD-ONB-001` | Low |
| T-11 | B3 | Information disclosure | Personal data copied into audit payloads or logs | Shared masking function for audit, log and AI (`SEC-ONB-006`, [05-data-model §Audit payload security](../05-data-model.md#audit-payload-security)) | `SEC-ONB-006` | Medium until the masking function is built |
| T-12 | B4 | Information disclosure | Unmasked ID number, health data or CV sent to an external AI or OCR provider | Mask before send; if masking fails, do not send (NFR-AI-02); provider location decided in Q-15 | `AI-ONB-002` | Medium until Q-15 is closed |
| T-13 | B4 | Tampering | Prompt injection through text in an uploaded document changes the AI output | Document text passed as data; output validated against a schema; AI never writes data — only `applyAiSuggestion` by a user does (BR-COM-02) | `AI-ONB-006` | Medium |
| T-14 | B6 | Tampering / EoP | Malicious PDF or image exploits the OCR parser | Allowed types PDF, JPG, PNG; max 10 MB ([NFR reference workload](../requirements/non-functional-requirements.md#reference-workload)); file stored before parse; parser runs without write access to business data | `SEC-ONB-007` (proposed) | Medium — malware scanning not yet decided |
| T-15 | B6 | Denial of service | Very large or many uploads block OCR for others | Size limit; OCR in the background after 15 s (NFR-PERF-01); per-user rate limit (Redis, see [redis-usage](../../../architecture/redis-usage.md)) | `PERF-ONB-001` | Low |
| T-16 | B5 | Information disclosure | Mail sent to the wrong person or twice | Mail only on explicit HR action (BR-ONB-10); outbox `dedup_key` | `AVAIL-ONB-002` | Low |
| T-17 | B2 | Information disclosure | Error response exposes stack trace or SQL | RFC 7807 Problem Details without internal detail; `traceId` only | API contract tests | Low |
| T-18 | B2 | Repudiation | HR acts on behalf of a new hire without trace | `on_behalf = true` audited ([permissions.md §2](../permissions.md#2-data-scopes)) | `AUD-ONB-002` | Low |

## 4. Security requirements added by this model

These are proposed and need an owner decision before they become NFRs.

| ID | Requirement | Reason |
|---|---|---|
| SEC-ONB-007 (proposed) | Scan every uploaded file for malware before OCR; reject on detection | T-14 |
| SEC-ONB-008 (proposed) | Rate limit portal sign-in and upload per user and per IP | T-01, T-15 |
| SEC-ONB-009 (proposed) | Signed URLs for document images expire in ≤ 5 minutes and are never written to logs | T-08 |

## 5. Open questions

| ID | Question | Blocks |
|---|---|---|
| Q-15 | Where OCR and AI run (inside Việt Nam or abroad) | T-12 residual risk |
| THR-ONB-Q1 | Which malware scanner is available on the target host (ClamAV container or a managed service)? | SEC-ONB-007 |
| THR-ONB-Q2 | Is the internal part of HRM limited to the company network, or Internet-facing with OIDC only? | B1 controls |

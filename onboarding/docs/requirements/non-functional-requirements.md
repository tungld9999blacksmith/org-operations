# Non-Functional Requirements — HRM · Onboarding V1

> Design status: DRAFT (proposed thresholds, waiting for the technical team and HR)
> Implementation status: TARGET; verification is PLANNED unless evidence says otherwise

A requirement is not complete merely because the implementation exists; its verification method must pass under the documented reference workload.

Codes follow the catalog of the HRM group ([hrm/requirements/non-functional-requirements.md](../../../requirements/non-functional-requirements.md)); the table below adds measurement and verification for the Onboarding module. `NFR-TIME-01` is a new code.

| ID | Statement | Rationale | Measurement | Verification method | Status |
|---|---|---|---|---|---|
| NFR-PERF-01 | OCR of one document shall return in ≤ 15 s; after that it runs in the background and reports when it is done | New hires submit from a phone | P95 OCR time by document type | `PERF-ONB-001` | DRAFT / PLANNED |
| NFR-PERF-02 | The process list and the tracking board shall load in ≤ 2 s (P95) with 500 open cases | Used by HR every day | P95 `listProcesses`, `getReadinessBoard` | `PERF-ONB-002` load test | DRAFT / PLANNED |
| NFR-PERF-03 | Publishing a process with 10 people and 12 steps shall complete in ≤ 5 s | G8 | P95 `publishProcess` | `PERF-ONB-003` | DRAFT / PLANNED |
| NFR-TIME-01 | `timeStatus` shall reflect the server clock within ≤ 1 minute; reminders and escalation run at the threshold ± 5 minutes | BR-ONB-07, 20 | Delay between the overdue time and the status/reminder | `TIME-ONB-001` test with a fake clock | DRAFT / PLANNED |
| NFR-SEC-01 | Document photos and personal data shall be encrypted at rest and in transit | Sensitive data | Storage configuration, TLS | `SEC-ONB-001` review | DRAFT / PLANNED |
| NFR-SEC-02 | Permissions by role and scope (Own / Team / Dept / All) shall be enforced in the API | The UI is not a trust boundary | 0 unauthorized accesses in the authorization test set | `SEC-ONB-002` API authz tests | DRAFT / PLANNED |
| NFR-SEC-03 | Every view of a document photo shall be logged (who, when, which document) | Traceability | 100% of views are logged | `SEC-ONB-003` | DRAFT / PLANNED |
| NFR-SEC-04 | The new hire portal uses a temporary account that sees only its own case and ends when the official account exists or the case is cancelled | People outside the company | Test of access to other cases | `SEC-ONB-004` | DRAFT / PLANNED |
| NFR-SEC-05 | Links in letters shall not contain personal data; sign-in is required | Letters can be forwarded | Review of the letter templates | `SEC-ONB-005` | DRAFT / PLANNED |
| NFR-PDP-01 | The consent record is stored (content, version, time) and can be withdrawn | Luật 91/2025/QH15 (Personal Data Protection Law) | Consent record exists before any file | `PDP-ONB-001` | DRAFT / PLANNED |
| NFR-PDP-02 | Data has a retention period; afterwards it is deleted or anonymized (candidates who do not join) | BR-DOC-12 | Deletion job by policy | `PDP-ONB-002` | OPEN (Q-07) |
| NFR-AI-01 | Every AI result shall be logged: model, version, time, user, masked input, output | AI-4 | 100% of AI calls are logged | `AI-ONB-001` | DRAFT / PLANNED |
| NFR-AI-02 | Sensitive data shall be masked before AI; what cannot be masked is not sent | AI-5 | Test set with citizen ID numbers and health data | `AI-ONB-002` | DRAFT / PLANNED |
| NFR-AI-03 | OCR returns a confidence per field; the threshold is configurable per field group | BR-DOC-02 | The threshold changes without a deployment | `AI-ONB-003` | DRAFT / PLANNED |
| NFR-AI-05 | When AI/OCR fails or is slow, the user can still enter the data by hand | No dependency on AI | Test with the AI service switched off | `AI-ONB-005` | DRAFT / PLANNED |
| NFR-AI-06 | AI runs with the permissions of the current user; it has none of its own | Least privilege | Test AI calls with a low role | `AI-ONB-006` | DRAFT / PLANNED |
| NFR-AVAIL-01 | Availability ≥ 99.5% during working hours | HR and new hires depend on it | Uptime per month | Monitoring | DRAFT / PLANNED |
| NFR-AVAIL-02 | Reminders and escalation shall not be lost on restart | BR-ONB-07 | 0 lost reminders in the restart test | `AVAIL-ONB-002` | DRAFT / PLANNED |
| NFR-AUD-01 | The audit log is never changed or deleted; kept for the period set by HR/Legal | BR-COM-03, M4 Inspection | DB permission INSERT only | `AUD-ONB-001` | DRAFT / PLANNED |
| NFR-AUD-02 | From one case, steps, tickets, documents, Asset ledger, letters, and AI results can be traced | Traceability | End-to-end trace test | `AUD-ONB-002` | DRAFT / PLANNED |
| NFR-UX-01 | Follows the HRM design system (prefix `hrm-`) | Consistency | UI review | Design review | DRAFT / PLANNED |
| NFR-UX-02 | The new hire portal works well on a phone (take and upload photos) | New hires use phones | Test at 360 px | `A11Y-ONB-002` | DRAFT / PLANNED |
| NFR-UX-03 | English UI, Vietnamese names displayed correctly; dates `dd/mm/yyyy`, 24-hour times | Users in Việt Nam | Review | Design review | DRAFT / PLANNED |
| NFR-ACC-001 | State is not shown by color alone; controls work with the keyboard, focus is visible | WCAG 2.1 AA | axe + keyboard check | `A11Y-ONB-001` | DRAFT / PLANNED |
| NFR-INT-01 | V1 receives offer data as a file; an API connection point exists for a later phase | eHiring not decided (Q-02) | File import succeeds | `INT-ONB-001` | DRAFT / PLANNED |
| NFR-INT-02 | Email and notifications use the same service as the ticket platform | One notification channel | Architecture review | ADR-005 | DRAFT / PLANNED |

## Reference workload

- 500 open onboarding cases; 50 running processes; 12 steps on average, 3 results per step.
- 50 concurrent users (HR, back office); peak of 200 new hires per month; 10 documents per person.
- Document files at most 10 MB; PDF, JPG, PNG.

## Open operational policies

The retention period for candidates who do not join (Q-07), OCR/AI processing inside or outside the country (Q-15, NFR-PDP-05), and backup and RPO/RTO, which depend on the deployment platform, are not decided.

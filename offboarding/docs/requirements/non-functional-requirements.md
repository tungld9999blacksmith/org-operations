# Non-Functional Requirements — HRM · Offboarding V1

> Design status: DRAFT (proposed thresholds, to be confirmed by the technical team and HR)
> Implementation status: TARGET; verification is PLANNED unless evidence says otherwise

A requirement is not complete merely because the implementation exists; its verification method must pass under the documented reference workload.

Codes follow the HRM group catalog ([hrm/requirements/non-functional-requirements.md](../../../requirements/non-functional-requirements.md)) and the [Onboarding NFR](../../../onboarding/docs/requirements/non-functional-requirements.md). The table below lists requirements with a specific focus in Offboarding; the shared requirements (SEC-01…03, AI-01…06, AUD, UX, ACC) apply unchanged.

| ID | Statement | Rationale | Measurement | Verification method | Status |
|---|---|---|---|---|---|
| NFR-PERF-02 | The offboarding case list and shared progress shall load in ≤ 2 s (P95) with 200 open cases | HR uses them daily | P95 `listOffboardings`, `getOffboardingTracker` | `PERF-OFB-001` | DRAFT / PLANNED |
| NFR-TIME-01 | `timeStatus` matches the server clock within ≤ 1 minute; reminders and escalations fire at the right threshold ± 5 minutes | BR-OFB-17 | Status and reminder latency | `TIME-OFB-001` fake clock | DRAFT / PLANNED |
| NFR-OFB-01 | The alert "account still open after the LWD" shall fire within ≤ 5 minutes after 23:59 on the LWD | BR-OFB-06, GO1 | Alert time | `TIME-OFB-002` | DRAFT / PLANNED |
| NFR-OFB-02 | An LWD change shall recompute every `dueAt`, locking time, and payment deadline in one transaction ≤ 3 s | No mismatch in the recovery schedule | P95 `changeLastWorkingDay` | `PERF-OFB-002` | DRAFT / PLANNED |
| NFR-SEC-02 | Debts, settlement, and exit interview shall not be returned to roles without permission, including in messages and notifications | BR-OFB-16, privacy | 0 leaks in the test suite by role | `SEC-OFB-001` | DRAFT / PLANNED |
| NFR-SEC-06 | The leaver loses access to company systems at the end of the LWD but can still see the leaver portal (documents, settlement) through a temporary account until the case is closed | Documents are still needed after the LWD | Access test after the LWD | `SEC-OFB-002` | OPEN |
| NFR-SEC-07 | Project handover content is not stored in HRM if D-OFB-04 is confirmed | Project secrets | Review of schema and payloads | `SEC-OFB-003` | OPEN (D-OFB-04) |
| NFR-PDP-02 | Data of former employees has a retention period; it is anonymized when it expires | Luật 91/2025/QH15 (Personal Data Protection Law) | Policy job | `PDP-OFB-001` | OPEN (Q-07) |
| NFR-INT-01 | V1 exports the settlement input as a file; an API connection point exists for a later phase | Payroll not confirmed | File exported in the right format | `INT-OFB-001` | DRAFT — conflicts with D-OFB-05 |
| NFR-AVAIL-02 | Account locking schedules, reminders, and escalations are not lost on restart | BR-OFB-06 | 0 lost schedules | `AVAIL-OFB-001` | DRAFT / PLANNED |
| NFR-AUD-02 | From one case, trace the request, handover, recovery, clearance, settlement, documents, and AI results | Inspection M4 | Traceability test | `AUD-OFB-001` | DRAFT / PLANNED |

## Reference workload

- 200 open offboarding cases; on average 13 steps, 6 recovery items, and 8 handover items per person.
- A downsizing batch of at most 100 people with the same LWD.
- 50 concurrent users.

## Open operational policies

Retention period for data of former employees (Q-07); Payroll integration (D-OFB-05); how leavers get access after the LWD (NFR-SEC-06).

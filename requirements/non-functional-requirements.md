# Non-functional requirements — HR management cluster

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

The numeric thresholds are **proposals**; the technical team and HR need to settle them.

## Security and permissions

| ID | Requirement |
|---|---|
| NFR-SEC-01 | Document images and personal data are encrypted at rest and in transit |
| NFR-SEC-02 | Permissions by role and by data scope (Own / Team / Dept / All / Step) as in the ticket spec. The system Admin cannot view document contents |
| NFR-SEC-03 | Every view of a document image is logged (who, when, which document) |
| NFR-SEC-04 | The new hire portal uses a temporary account that sees only its own case and expires when the official account exists or when the case is canceled |
| NFR-SEC-05 | Links in onboarding emails contain no personal data; signing in is required to view |

## Personal data

| ID | Requirement |
|---|---|
| NFR-PDP-01 | Store the consent record: consented content, version, time. Consent can be withdrawn and the consequences are recorded |
| NFR-PDP-02 | Each data type has a retention period; after it ends, the data is deleted or anonymized. Separate periods apply to candidates who do not take the job and to former employees |
| NFR-PDP-03 | Employees can view their own data and request corrections |
| NFR-PDP-04 | Sensitive data (health, background, identity numbers) is labeled and has separate access rights |
| NFR-PDP-05 | Determine where data is stored and processed (domestic / abroad) for the OCR and AI services before deployment (Q-15) |

## AI

| ID | Requirement |
|---|---|
| NFR-AI-01 | Every AI result is logged: model, version, time, user, masked input, output |
| NFR-AI-02 | Sensitive data is masked before it is sent to AI. If it cannot be masked, it is not sent |
| NFR-AI-03 | OCR returns a confidence for each field. The threshold is configured per field group, without code changes |
| NFR-AI-04 | Measure OCR accuracy per document type on a real sample set before turning on autofill; track the HR correction rate in operation |
| NFR-AI-05 | When the AI service fails or is slow, users can still work by manual entry |
| NFR-AI-06 | AI has no permissions of its own; it runs with the permissions of the current user |

## Performance and availability

| ID | Requirement |
|---|---|
| NFR-PERF-01 | OCR of one document returns a result in ≤ 15 seconds; past that, it runs in the background and notifies when done |
| NFR-PERF-02 | List screens and tracking boards load in ≤ 2 seconds with 500 open cases |
| NFR-PERF-03 | Create a case and issue tickets from a template in ≤ 5 seconds |
| NFR-AVAIL-01 | Availability ≥ 99.5% during working hours |
| NFR-AVAIL-02 | Due date reminders and the access revocation schedule are not missed when the system restarts |

## Audit and traceability

| ID | Requirement |
|---|---|
| NFR-AUD-01 | The audit log cannot be edited or deleted; it is kept at least for the period set by HR / Legal |
| NFR-AUD-02 | From one case you can trace: checklist, child tickets, documents, Asset ledger, sent emails, AI results |
| NFR-AUD-03 | Inspection can read logs and cases in read-only mode for the matters assigned to it |

## Usability and interface

| ID | Requirement |
|---|---|
| NFR-UX-01 | Follow the HRM design rules in [CLAUDE.md](../CLAUDE.md) |
| NFR-UX-02 | The new hire portal works well on phones (photographing and uploading documents) |
| NFR-UX-03 | English interface; dates `dd/mm/yyyy`, 24-hour time |
| NFR-UX-04 | Status is never shown by color alone; there is always text |

## Integration

| ID | Requirement |
|---|---|
| NFR-INT-01 | V1 receives offer data and exports settlement inputs by file; the API integration point is designed for a later phase |
| NFR-INT-02 | Email and in-app notifications share the services of the ticket platform |
| NFR-INT-03 | Email templates, document templates, and checklist templates are configurable, with versions and effective dates |

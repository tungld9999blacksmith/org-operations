# Specifications — Onboarding

Detailed specifications for the increments in [09-step-7-readiness](../09-step-7-readiness.md). Each feature has its own folder, named after the feature, and each folder contains the documents for that feature:

| File | Content |
|---|---|
| `us-NNN.ff.md` | Functional specification: business behaviour, user stories, use cases, business rules, acceptance criteria |
| `us-NNN.entity.md` | Entity specification: attributes, keys, lifecycle, integrity rules |
| `us-NNN.api.md` | API technical specification: endpoints, validation, processing, errors |
| `us-NNN.fe.md` | Frontend technical specification: screens, components, state, API integration |
| `us-005.agent.md` | AI agent specification (checklist assistant only) |

Where to start: read the `ff` file for the behavior, then the file for your layer. Section 24 of each `ff` file and the last sections of the other files list the open questions.

## Index

| Sprint | Feature | Folder | FF | Entity | API | FE |
|---|---|---|---|---|---|---|
| 2 | FEAT-ONB-001 Process setup and publish | [process-setup-and-publish](./process-setup-and-publish/) | [ff](./process-setup-and-publish/us-001.ff.md) | [entity](./process-setup-and-publish/us-001.entity.md) | [publishProcess](./process-setup-and-publish/us-001.api.md) | [P-ONB-03](./process-setup-and-publish/us-001.fe.md) |
| 2 | FEAT-ONB-006 Onboarding templates | [onboarding-templates](./onboarding-templates/) | [ff](./onboarding-templates/us-006.ff.md) | [ENT-ONB-006](./onboarding-templates/us-006.entity.md) | [listTemplates, createTemplate, updateTemplate](./onboarding-templates/us-006.api.md) | [P-ONB-08](./onboarding-templates/us-006.fe.md) |
| 3 | FEAT-ONB-002 Owner assignment and execution tickets | [assignment-and-execution-tickets](./assignment-and-execution-tickets/) | [ff](./assignment-and-execution-tickets/us-002.ff.md) | [ENT-TKT-001](./assignment-and-execution-tickets/us-002.entity.md) | [completeTicket](./assignment-and-execution-tickets/us-002.api.md) | [P-ONB-09/10](./assignment-and-execution-tickets/us-002.fe.md) |
| 4 | FEAT-ONB-003 Readiness, reminders, and onboarding letters | [readiness-tracking-reminders-mail](./readiness-tracking-reminders-mail/) | [ff](./readiness-tracking-reminders-mail/us-003.ff.md) | [ENT-ONB-003](./readiness-tracking-reminders-mail/us-003.entity.md) | [getReadinessBoard, getCase, createMailDraft, sendMail](./readiness-tracking-reminders-mail/us-003.api.md) | [P-ONB-01/04](./readiness-tracking-reminders-mail/us-003.fe.md) |
| 4 | AGT-ONB-001 Checklist AI agent | [checklist-ai-agent](./checklist-ai-agent/) | — | — | — | [agent](./checklist-ai-agent/us-005.agent.md) |
| 7 | FEAT-ONB-004 New-hire portal and document review (P2) | [new-hire-portal-documents](./new-hire-portal-documents/) | [ff](./new-hire-portal-documents/us-004.ff.md) | [ENT-ONB-004](./new-hire-portal-documents/us-004.entity.md) | [uploadDocument, acceptDocument](./new-hire-portal-documents/us-004.api.md) | [P-ONB-05/06, 12–18](./new-hire-portal-documents/us-004.fe.md) |

## Implementation status

Status on 2026-12-27. "Prototype" means a screen with mock data and no API calls.

| Feature | Backend | Frontend | Open decisions that block it |
|---|---|---|---|
| FEAT-ONB-001 | Implemented | Partial | None |
| FEAT-ONB-006 | Implemented | Partial | None |
| FEAT-ONB-002 | Implemented | Prototype | None |
| FEAT-ONB-003 | Implemented (SMTP not tested) | Prototype | None |
| AGT-ONB-001 | Partial (not tested with a real model) | Prototype | Q-27, Q-15 |
| FEAT-ONB-004 | Partial (fake OCR adapter) | Prototype | Q-04, Q-06, Q-14, Q-15 |

The first lines of each file state the status in detail. Update this table in the same change. Limits of the backend are listed in [api/README](../api/README.md#implementation-status).

Not yet written: US-ONB-19 and US-ONB-32 (import and portal Q&A; waiting for Q-02, Q-15, Q-27); the Phase P3 features (integration plan, orientation, assessment).

Each API operation has a specification only when the business rules are not fully covered by [openapi.yaml](../api/openapi.yaml) and [acceptance criteria](../06-acceptance-criteria.md).

## Conventions

| Item | Convention |
|---|---|
| Folder | One folder per feature, named in English kebab-case after the feature (for example `readiness-tracking-reminders-mail/`). Sprint is in the index above |
| File name | `us-NNN.{ff,entity,api,fe}.md` inside the folder; `us-NNN.agent.md` for the AI agent. `NNN` matches the feature number (FEAT-ONB-NNN; the agent is `005`, so templates are `006`) |
| Language | English for everything, including UI labels, screen names, and status values. Names of people keep their Vietnamese spelling; Vietnamese laws keep their original name with an English gloss |
| IDs | `FEAT-ONB-NNN`, `ENT-ONB-NNN` / `ENT-TKT-NNN`, `AGT-ONB-NNN`, business rules `BR-ONB-NN`, acceptance criteria `AC-UC-ONB-NN` |
| Error codes | Use only the codes listed in [api/README](../api/README.md) |
| Status | `Draft` → `Review` → `Approved` (approval table at the end of each file) |
| Source of truth | HTTP contract: `openapi.yaml`; business rules: [business-rules](../requirements/business-rules.md); specifications explain how the behaviour is built |

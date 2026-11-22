# Specifications — Offboarding

Detailed specifications for the increments in [09-step-7-readiness](../09-step-7-readiness.md). The conventions are the same as the [onboarding specifications](../../../onboarding/docs/specs/README.md).

## Index

| Sprint | Feature | Folder | FF | Entity | API | FE |
|---|---|---|---|---|---|---|
| 5 | FEAT-OFB-001 Offboarding case by LWD | [offboarding-case-by-lwd](./offboarding-case-by-lwd/) | [ff](./offboarding-case-by-lwd/us-001.ff.md) | [ENT-OFB-001 OffboardingProcess + Leaver](./offboarding-case-by-lwd/us-001.entity.md) | [changeLastWorkingDay](./offboarding-case-by-lwd/us-001.api.md) | [P-OFB-02](./offboarding-case-by-lwd/us-001.fe.md) |
| 5 | FEAT-OFB-003 Asset and access recovery | [asset-and-access-recovery](./asset-and-access-recovery/) | [ff](./asset-and-access-recovery/us-003.ff.md) | [ENT-OFB-003](./asset-and-access-recovery/us-003.entity.md) | [recordAssetReturn, completeAccessRevocation](./asset-and-access-recovery/us-003.api.md) | [P-OFB-02/09](./asset-and-access-recovery/us-003.fe.md) |
| 6 | FEAT-OFB-002 Handover of work | [handover](./handover/) | [ff](./handover/us-002.ff.md) | [ENT-OFB-002 HandoverItem](./handover/us-002.entity.md) | [respondHandoverItem](./handover/us-002.api.md) | [P-OFB-07](./handover/us-002.fe.md) |
| 6 | FEAT-OFB-004 Clearance and case closure | [clearance-and-case-closure](./clearance-and-case-closure/) | [ff](./clearance-and-case-closure/us-004.ff.md) | [ENT-OFB-004](./clearance-and-case-closure/us-004.entity.md) | [submitClearance, closeOffboarding](./clearance-and-case-closure/us-004.api.md) | [P-OFB-08/09](./clearance-and-case-closure/us-004.fe.md) |
| 8 | FEAT-OFB-005 Resignation, settlement, and documents | [resignation-settlement-documents](./resignation-settlement-documents/) | [ff](./resignation-settlement-documents/us-005.ff.md) | [ENT-OFB-005](./resignation-settlement-documents/us-005.entity.md) | [createResignationRequest, sendSettlementInput](./resignation-settlement-documents/us-005.api.md) | [P-OFB-03/10](./resignation-settlement-documents/us-005.fe.md) |

Shared from Onboarding: [ENT-TKT-001 ExecutionTicket](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.entity.md), [completeTicket](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.api.md), and the asset ledger described in [the assignment specification](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.ff.md).

Not yet written: exit interview (US-OFB-12, Phase P3); manager-created resignation proposal (D-OFB-01); annual-leave payment form that calls the Payroll API (D-OFB-05, F-OFB-22); guidance assistant (US-OFB-17, Q-27). The Sprint 8 specification waits for decisions D-OFB-03 and D-OFB-05 (see [FF section 23](./resignation-settlement-documents/us-005.ff.md#23-partner--stakeholder-notes)).

## Conventions

| Item | Convention |
|---|---|
| Folder | One folder per feature, named in English kebab-case after the feature (for example `handover/`). Sprint is in the index above |
| File name | `us-NNN.{ff,entity,api,fe}.md` inside the folder. `NNN` matches the feature number (FEAT-OFB-NNN) |
| Language | English for all prose and headings. UI labels, screen names, and status values stay in the language of the product (Vietnamese) |
| IDs | `FEAT-OFB-NNN`, `ENT-OFB-NNN`, business rules `BR-OFB-NN`, acceptance criteria `AC-UC-OFB-NN` |
| Error codes | Use only the codes listed in [api/README](../api/README.md) |
| Status | `Draft` → `Review` → `Approved` (approval table at the end of each file) |

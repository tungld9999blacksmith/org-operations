# Master Traceability Matrix — HRM · Offboarding V1

> Design status: TARGET V1
> Test status: no backend code yet; every verification code (`INT-*`, `UNIT-*`, `PERF-*`, `SEC-*`, `E2E-*`) is PLANNED until there is evidence of a CI run (ADR-017)

## Functional traceability

One line per user story: requirement → use case → acceptance criteria → screen → C3 component → API → table → source module and runtime pattern (S01…, see [API traceability](../architecture/uml/03-api-traceability.md)) → verification.

| Requirement | Priority | Use Case | Acceptance Criteria | Screen | C4 Component | API operationId | Database | Target module / UML | Verification |
|---|---|---|---|---|---|---|---|---|---|
| US-OFB-01 | Must · 5 | UC-OFB-01 | AC-UC-OFB-01 | P-OFB-03, 06 | Resignation | `calculateEarliestLastWorkingDay`, `createResignationRequest` | `ofb_resignation_request` | `Modules/Offboarding/Features (Resignations)`; S01, S02 | `INT-OFB-001` PLANNED |
| US-OFB-02 | Should · 5 | UC-OFB-01 | AC-UC-OFB-01 | P-OFB-03, 06 | Resignation | `getResignationRequest`, `decideResignationRequest` | `ofb_resignation_request` | `Modules/Offboarding/Features (Resignations)`; S01, S02 | `INT-OFB-002` PLANNED |
| US-OFB-03 | Must · 5 | UC-OFB-02, UC-OFB-10, UC-OFB-04 | AC-UC-OFB-02 | P-OFB-01, 02; P-OFB-08, 09 | Offboarding Planning, Recovery | `createOffboarding`, `listReturnItems` | `ofb_process, ofb_leaver, ofb_return_item, ofb_access_revocation, shared_asset_ledger` | `Modules/Offboarding/Features (Cases)`; `Modules/Offboarding/Features (Recovery)`; S03, S01 | `INT-OFB-003` PLANNED |
| US-OFB-04 | Must · 3 | UC-OFB-13 | AC-UC-OFB-13 | P-OFB-06, 07 | Privacy Filter | `getMyOffboarding` | `ofb_leaver, ofb_handover_item` | `Modules/Offboarding/Features (Portal)`; S07 | `INT-OFB-004` PLANNED |
| US-OFB-05 | Must · 5 | UC-OFB-03 | AC-UC-OFB-03 | P-OFB-06, 07, 08; P-OFB-06, 07 | Handover, Privacy Filter | `respondHandoverItem`, `getMyHandoverInbox` | `ofb_handover_item, ofb_handover_session, ofb_handover_completion, ofb_leaver` | `Modules/Offboarding/Features (Handover)`; `Modules/Offboarding/Features (Portal)`; S05, S07 | `INT-OFB-005` PLANNED |
| US-OFB-06 | Must · 3 | UC-OFB-05 | AC-UC-OFB-05 | P-OFB-08, 09 | Recovery | `listAccessRevocations`, `completeAccessRevocation`, `requestMailForwarding` | `ofb_return_item, ofb_access_revocation, shared_asset_ledger` | `Modules/Offboarding/Features (Recovery)`; S01, S02 | `INT-OFB-006` PLANNED |
| US-OFB-07 | Must · 3 | UC-OFB-05 | AC-UC-OFB-05 | P-OFB-08, 09 | Recovery | `listAccessRevocations` | `ofb_return_item, ofb_access_revocation, shared_asset_ledger` | `Modules/Offboarding/Features (Recovery)`; S01 | `INT-OFB-007` PLANNED |
| US-OFB-08 | Must · 5 | UC-OFB-06 | AC-UC-OFB-06 | P-OFB-06, 09, 10 | Clearance & Settlement | `listClearances`, `submitClearance` | `ofb_clearance, ofb_settlement_input, ofb_document` | `Modules/Offboarding/Features (Clearance), Settlement, Documents`; S07, S02 | `INT-OFB-008` PLANNED |
| US-OFB-09 | Must · 8 | UC-OFB-07 | AC-UC-OFB-07 | P-OFB-06, 09, 10 | Clearance & Settlement | `getSettlementInput`, `sendSettlementInput` | `ofb_clearance, ofb_settlement_input, ofb_document` | `Modules/Offboarding/Features (Clearance), Settlement, Documents`; S07, S06 | `INT-OFB-009` PLANNED |
| US-OFB-10 | Must · 3 | UC-OFB-14 | AC-UC-OFB-14 | P-OFB-01, 02 | Offboarding Planning | `listOffboardings` | `ofb_process, ofb_leaver, ofb_return_item` | `Modules/Offboarding/Features (Cases)`; S01 | `INT-OFB-010` PLANNED |
| US-OFB-11 | Should · 5 | UC-OFB-07 | AC-UC-OFB-07 | P-OFB-06, 09, 10 | Clearance & Settlement | `createOffboardingDocumentDraft`, `issueOffboardingDocument`, `recordDocumentSigned` | `ofb_clearance, ofb_settlement_input, ofb_document` | `Modules/Offboarding/Features (Clearance), Settlement, Documents`; S02 | `INT-OFB-011` PLANNED |
| US-OFB-12 | Could · 5 | UC-OFB-08 | AC-UC-OFB-08 | P-OFB-04, 06 | Exit Interview | `recordExitInterview`, `getExitInterviewReport` | `ofb_exit_interview` | `Modules/Offboarding/Features (ExitInterviews)`; S02, S07 | `INT-OFB-012` PLANNED |
| US-OFB-13 | Should · 3 | UC-OFB-01 | AC-UC-OFB-01 | P-OFB-03, 06 | Resignation | `withdrawResignationRequest` | `ofb_resignation_request` | `Modules/Offboarding/Features (Resignations)`; S02 | `INT-OFB-013` PLANNED |
| US-OFB-14 | Must · 5 | UC-OFB-02, UC-OFB-10 | AC-UC-OFB-10 | P-OFB-01, 02; P-OFB-02; P-OFB-02, 08 | Offboarding Planning, Assignment & Outcomes | `createOffboarding`, `getOffboarding`, `updateOffboarding`, `publishOffboarding`, `addLeavers`, `updateLeaver`, `createOffboardingStep`, `updateOffboardingStep`, `deleteOffboardingStep`, `createOffboardingPrepTask`, `updateOffboardingPrepTask` | `ofb_process, ofb_leaver, ofb_return_item, ofb_step, ofb_step_variant, ofb_outcome, ofb_outcome_ack, ofb_prep_task` | `Modules/Offboarding/Features (Cases)`; `Modules/Offboarding/Features (Steps)`; `Modules/Offboarding/Features (Outcomes)`; S03, S01, S02 | `INT-OFB-014` PLANNED |
| US-OFB-15 | Must · 8 | UC-OFB-11 | AC-UC-OFB-11 | P-OFB-02 | Offboarding Planning | `assignOffboardingStep`, `createOffboardingStepTicket` | `ofb_step, ofb_step_variant` | `Modules/Offboarding/Features (Steps)`; S02 | `INT-OFB-015` PLANNED |
| US-OFB-16 | Must · 5 | UC-OFB-12 | AC-UC-OFB-12 | P-OFB-02, 08 | Assignment & Outcomes | `createOffboardingOutcome`, `completeOffboardingOutcome`, `reopenOffboardingOutcome` | `ofb_outcome, ofb_outcome_ack, ofb_prep_task` | `Modules/Offboarding/Features (Outcomes)`; S02 | `INT-OFB-016` PLANNED |
| US-OFB-17 | Could · 5 | UC-OFB-13 | AC-UC-OFB-13 | P-OFB-06 | AI Gateway | n/a — waits for Q-27 | n/a | n/a | `INT-OFB-017` PLANNED |
| US-OFB-18 | Must · 5 | UC-OFB-03 | AC-UC-OFB-03 | P-OFB-06, 07, 08 | Handover | `listHandoverItems`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems` | `ofb_handover_item, ofb_handover_session, ofb_handover_completion` | `Modules/Offboarding/Features (Handover)`; S01, S02, S05 | `INT-OFB-018` PLANNED |
| US-OFB-19 | Should · 5 | UC-OFB-03, UC-OFB-13 | AC-UC-OFB-03 | P-OFB-06, 07, 08; P-OFB-08 | Handover, Privacy Filter + Offboarding Planning | `scheduleHandoverSession`, `confirmHandoverComplete`, `postOffboardingMessage` | `ofb_handover_item, ofb_handover_session, ofb_handover_completion, ofb_task_progress, ofb_track_message` | `Modules/Offboarding/Features (Handover)`; `Modules/Offboarding/Features (Tracking)`; S02 | `INT-OFB-019` PLANNED |
| US-OFB-20 | Should · 5 | UC-OFB-13 | AC-UC-OFB-13 | P-OFB-08 | Privacy Filter + Offboarding Planning | `getOffboardingTracker`, `postOffboardingTaskProgress`, `listOffboardingMessages`, `postOffboardingMessage` | `ofb_task_progress, ofb_track_message` | `Modules/Offboarding/Features (Tracking)`; S07, S02 | `INT-OFB-020` PLANNED |
| US-OFB-21 | Must · 5 | UC-OFB-14, UC-OFB-10, UC-OFB-13 | AC-UC-OFB-14 | P-OFB-01, 02; P-OFB-08 | Offboarding Planning, Privacy Filter + Offboarding Planning | `listOffboardings`, `getOffboarding`, `getOffboardingTracker` | `ofb_process, ofb_leaver, ofb_return_item, ofb_task_progress, ofb_track_message` | `Modules/Offboarding/Features (Cases)`; `Modules/Offboarding/Features (Tracking)`; S01, S07 | `INT-OFB-021` PLANNED |
| US-OFB-22 | Must · 3 | UC-OFB-15 | AC-UC-OFB-15 | P-OFB-01, 02 | Offboarding Planning | `changeLastWorkingDay` | `ofb_process, ofb_leaver, ofb_return_item` | `Modules/Offboarding/Features (Cases)`; S04 | `INT-OFB-022` PLANNED |
| US-OFB-23 | Must · 3 | UC-OFB-09 | AC-UC-OFB-09 | P-OFB-01, 02 | Offboarding Planning | `closeOffboarding` | `ofb_process, ofb_leaver, ofb_return_item` | `Modules/Offboarding/Features (Cases)`; S02 | `INT-OFB-023` PLANNED |
| US-OFB-24 | Should · 3 | UC-OFB-11 | AC-UC-OFB-11 | P-OFB-02 | Offboarding Planning | `listOffboardingLibrary`, `listOffboardingExports` | `ofb_library_item` | `Modules/Offboarding/Features (Library)`; S01 | `INT-OFB-024` PLANNED |
| US-OFB-25 | Must · 3 | UC-OFB-04 | AC-UC-OFB-04 | P-OFB-08, 09 | Recovery | `listReturnItems`, `recordAssetReturn` | `ofb_return_item, ofb_access_revocation, shared_asset_ledger` | `Modules/Offboarding/Features (Recovery)`; S01, S02 | `INT-OFB-025` PLANNED |
| US-OFB-26 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-01 | n/a | n/a | `INT-OFB-026` PLANNED (after confirmation) |
| US-OFB-27 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-03 | n/a | n/a | `INT-OFB-027` PLANNED (after confirmation) |
| US-OFB-28 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-04 | n/a | n/a | `INT-OFB-028` PLANNED (after confirmation) |
| US-OFB-29 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-05 | n/a | n/a | `INT-OFB-029` PLANNED (after confirmation) |
| US-OFB-30 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-06 | n/a | n/a | `INT-OFB-030` PLANNED (after confirmation) |
| US-OFB-31 | Waiting for a decision | n/a | n/a | n/a | n/a | n/a — waits for D-OFB-07, Q-27 | n/a | n/a | `INT-OFB-031` PLANNED (after confirmation) |

## Quality/NFR traceability

| Requirement | ADR | C4 Component | API / Module | Implementation Mechanism | Verification |
|---|---|---|---|---|---|
| NFR-PERF-02 list ≤ 2 s P95 | ADR-004, 013 | Persistence | `listOffboardings` | Projection, index `last_working_day`, `due_at` | `PERF-OFB-001` PLANNED |
| NFR-TIME-01 `timeStatus` | ADR-006 | Due & Time Status (shared) | every response with `TimeInfo` | As in Onboarding; for the leaver shows "Behind schedule" | `UNIT-TIME-011…015` PLANNED |
| NFR-OFB-01, 02 | ADR-006 | Recovery | `AccessAfterLwdJob`, `PaymentDueJob` | Scan by `due_at`, alert HR + IT | `INT-JOB-OFB-001…002` PLANNED |
| NFR-SEC-02 privacy filtering | ADR-010 | Privacy Filter | `PrivacyBehavior` | DTO `[Sensitive]`; tests by role for every query that reads data of several parties | `INT-PRIV-001…010` PLANNED |
| NFR-SEC-06 access after the LWD | ADR-016 | Identity & Access | `getMyOffboarding` | Temporary account after the company account is locked — OPEN | `SEC-OFB-001` PLANNED |
| NFR-SEC-07 | ADR-014 | Identity & Access | `AuthorizationBehavior` | As in Onboarding | `INT-AUTHZ-OFB-*` PLANNED |
| NFR-PDP-02 retention period | — | Persistence | retention job | Waits for Q-07 | n/a — OPEN |
| NFR-INT-01 Payroll file export | ADR-011 | Clearance & Settlement | `sendSettlementInput`; `IPayrollExport` | SFTP file through the outbox | `INT-OFB-PAY-001` PLANNED |
| NFR-AVAIL-02 | ADR-015 | Background jobs | `shared_reminder_log` | As in Onboarding | `INT-JOB-001` PLANNED |
| NFR-AUD-02 | ADR-013 | Audit Log | `AuditInterceptor` | Trace from the case to handover, recovery, clearance | `INT-AUDIT-002` PLANNED |

## Conformance

All 53 operations in [openapi.yaml](../api/openapi.yaml) appear at least once in the API column through the user story that owns them; the full operation → owner table is in [03-api-traceability](../architecture/uml/03-api-traceability.md) and [07-folder-structure section 6](../07-folder-structure.md#6-api--folders-ownership). When you add or change an operation, update the contract, this table, and the integration tests together.

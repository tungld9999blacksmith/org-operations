# Master Traceability Matrix — HRM · Onboarding V1

> Design status: TARGET V1
> Test status: no backend code yet; every verification code (`INT-*`, `UNIT-*`, `PERF-*`, `SEC-*`, `E2E-*`) is PLANNED until there is evidence of a run in CI (ADR-017)

## Functional traceability

One line per user story: requirement → use case → acceptance criteria → screen → C3 component → API → table → source module and runtime pattern (S01…, see [API traceability](../architecture/uml/03-api-traceability.md)) → verification.

| Requirement | Priority | Use Case | Acceptance Criteria | Screen | C4 Component | API operationId | Database | Target module / UML | Verification |
|---|---|---|---|---|---|---|---|---|---|
| US-ONB-01 | Must · 5 · P1 | UC-ONB-01, UC-ONB-13 | AC-UC-ONB-01 | P-ONB-08; P-ONB-02, 03 | Onboarding Planning | `listTemplates`, `createTemplate`, `updateTemplate`, `createProcess` | `onb_template, onb_template_step, onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Templates)`; `Modules/Onboarding/Features (Processes)`; S01, S02 | `INT-ONB-001` PLANNED |
| US-ONB-02 | Must · 5 · P1 | UC-ONB-13, UC-ONB-02, UC-ONB-15 | AC-UC-ONB-13 | P-ONB-02, 03; P-ONB-03 (D-ONB-03, M-ONB-04) | Onboarding Planning, Assignment & Outcomes | `publishProcess`, `createStepTicket` | `onb_process, onb_process_person, onb_case, onb_step, tkt_ticket` | `Modules/Onboarding/Features (Processes)`; `Modules/Onboarding/Features (Assignment)`; S03, S04 | `INT-ONB-002` PLANNED |
| US-ONB-03 | Must · 3 · P1 | UC-ONB-03 | AC-UC-ONB-03 | P-ONB-09, 10 | Ticket Platform (M3) | `completeTicket` | `tkt_ticket, shared_asset_ledger` | `Modules/TicketManagement/Features (ExecutionTickets)`; S05 | `INT-ONB-003` PLANNED |
| US-ONB-04 | Must · 5 · P1 | UC-ONB-10 | AC-UC-ONB-10 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `getReadinessBoard`, `getCase` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S01 | `INT-ONB-004` PLANNED |
| US-ONB-05 | Should · 3 · P2 | UC-ONB-04, UC-ONB-07 | AC-UC-ONB-07 | P-ONB-12…18 | New-hire Portal, Case Documents | `getMyPortal` | `onb_consent, onb_document, onb_policy_ack` | `Modules/Onboarding/Features (Portal)`; S01 | `INT-ONB-005` PLANNED |
| US-ONB-06 | Should · 8 · P2 | UC-ONB-04 | AC-UC-ONB-04 | P-ONB-12…18 | New-hire Portal, Case Documents | `recordConsent`, `uploadDocument`, `updateDocumentFields`, `submitDocuments` | `onb_consent, onb_document, onb_policy_ack` | `Modules/Onboarding/Features (Portal)`; S02, S07 | `INT-ONB-006` PLANNED |
| US-ONB-07 | Should · 8 · P2 | UC-ONB-05, UC-ONB-04 | AC-UC-ONB-05 | P-ONB-05, 06; P-ONB-12…18 | Case Documents, New-hire Portal, Case Documents | `listReviewQueue`, `getDocumentReview`, `confirmDocumentField`, `requestDocumentSupplement`, `updateDocumentFields` | `onb_document, onb_document_field, onb_document_flag, onb_consent, onb_policy_ack` | `Modules/Onboarding/Features (Documents)`; `Modules/Onboarding/Features (Portal)`; S01, S02, S06 | `INT-ONB-007` PLANNED |
| US-ONB-08 | Should · 5 · P2 | UC-ONB-05 | AC-UC-ONB-05 | P-ONB-05, 06 | Case Documents | `getDocumentReview`, `acceptDocument` | `onb_document, onb_document_field, onb_document_flag` | `Modules/Onboarding/Features (Documents)`; S01, S02 | `INT-ONB-008` PLANNED |
| US-ONB-09 | Should · 3 · P2 | UC-ONB-06 | AC-UC-ONB-06 | P-ONB-05, 06 | Case Documents | `verifyOriginalDocument` | `onb_document, onb_document_field, onb_document_flag` | `Modules/Onboarding/Features (Documents)`; S02 | `INT-ONB-009` PLANNED |
| US-ONB-10 | Must · 5 · P1 | UC-ONB-07 | AC-UC-ONB-07 | P-ONB-04 | Messaging & Mail | `createMailDraft`, `sendMail` | `onb_mail` | `Modules/Onboarding/Features (Mail)`; S08, S06 | `INT-ONB-010` PLANNED |
| US-ONB-11 | Could · 5 · P3 | UC-ONB-09 | AC-UC-ONB-09 | P-ONB-07, 19, 20 | Onboarding Planning | `getIntegrationPlan`, `updateIntegrationPlan` | `onb_session, onb_session_attendee, onb_integration_plan` | `Modules/Onboarding/Features (Integration)`; S01, S02 | `INT-ONB-011` PLANNED |
| US-ONB-12 | Could · 3 · P3 | UC-ONB-09 | AC-UC-ONB-09 | P-ONB-07, 19, 20 | Onboarding Planning | `getIntegrationPlan` | `onb_session, onb_session_attendee, onb_integration_plan` | `Modules/Onboarding/Features (Integration)`; S01 | `INT-ONB-012` PLANNED |
| US-ONB-13 | Could · 5 · P3 | UC-ONB-08 | AC-UC-ONB-08 | P-ONB-07, 19, 20 | Onboarding Planning | `createSession`, `recordAttendance` | `onb_session, onb_session_attendee, onb_integration_plan` | `Modules/Onboarding/Features (Integration)`; S02 | `INT-ONB-013` PLANNED |
| US-ONB-14 | Could · 5 · P3 | UC-ONB-08 | AC-UC-ONB-08 | P-ONB-07, 19, 20 | Onboarding Planning | `recordAttendance` | `onb_session, onb_session_attendee, onb_integration_plan` | `Modules/Onboarding/Features (Integration)`; S02 | `INT-ONB-014` PLANNED |
| US-ONB-15 | Must · 5 · P1 | UC-ONB-10 | AC-UC-ONB-10 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `getReadinessBoard` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S01 | `INT-ONB-015` PLANNED |
| US-ONB-16 | Should · 5 · P3 | UC-ONB-11 | AC-UC-ONB-11 | P-ONB-02, 03 | Onboarding Planning | `removeProcessPerson` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S03 | `INT-ONB-016` PLANNED |
| US-ONB-17 | Should · 3 · P2 | UC-ONB-04 | AC-UC-ONB-04 | P-ONB-12…18 | New-hire Portal, Case Documents | `acknowledgePolicy` | `onb_consent, onb_document, onb_policy_ack` | `Modules/Onboarding/Features (Portal)`; S02 | `INT-ONB-017` PLANNED |
| US-ONB-18 | Must · 5 · P1 | UC-ONB-13, UC-ONB-02, UC-ONB-17 | AC-UC-ONB-13 | P-ONB-02, 03; P-ONB-03 | Onboarding Planning | `listProcesses`, `createProcess`, `getProcess`, `updateProcess`, `publishProcess`, `addProcessPeople`, `updateProcessPerson`, `createStep`, `updateStep`, `deleteStep` | `onb_process, onb_process_person, onb_case, onb_step, onb_step_variant` | `Modules/Onboarding/Features (Processes)`; `Modules/Onboarding/Features (Steps)`; S01, S02, S03 | `INT-ONB-018` PLANNED |
| US-ONB-19 | Should · 8 · P2 | UC-ONB-17 | AC-UC-ONB-17 | P-ONB-02, 03 | Onboarding Planning | `importProcessPeople` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S07 | `INT-ONB-019` PLANNED |
| US-ONB-20 | Must · 5 · P1 | UC-ONB-13 | AC-UC-ONB-13 | P-ONB-03 | Onboarding Planning | `setStepVariants` | `onb_step, onb_step_variant` | `Modules/Onboarding/Features (Steps)`; S02 | `INT-ONB-020` PLANNED |
| US-ONB-21 | Must · 8 · P1 | UC-ONB-14 | AC-UC-ONB-14 | P-ONB-03 (D-ONB-03, M-ONB-04) | Assignment & Outcomes | `listAssigneeAvailability`, `assignStep` | `onb_step, tkt_ticket` | `Modules/Onboarding/Features (Assignment)`; S01, S04 | `INT-ONB-021` PLANNED |
| US-ONB-22 | Must · 5 · P1 | UC-ONB-03, UC-ONB-14 | AC-UC-ONB-14 | P-ONB-09, 10 | Ticket Platform (M3) | `listMyTickets`, `acceptTicket`, `declineTicket`, `postTicketProgress` | `tkt_ticket, shared_asset_ledger` | `Modules/TicketManagement/Features (ExecutionTickets)`; S01, S05 | `INT-ONB-022` PLANNED |
| US-ONB-23 | Must · 3 · P1 | UC-ONB-03, UC-ONB-14 | AC-UC-ONB-14 | P-ONB-09, 10 | Ticket Platform (M3) | `listMyTickets`, `dispatchTicket` | `tkt_ticket, shared_asset_ledger` | `Modules/TicketManagement/Features (ExecutionTickets)`; S01, S05 | `INT-ONB-023` PLANNED |
| US-ONB-24 | Must · 8 · P1 | UC-ONB-15, UC-ONB-13 | AC-UC-ONB-15 | P-ONB-03 (D-ONB-03, M-ONB-04); P-ONB-03 (AI suggestion block) | Assignment & Outcomes, AI Gateway | `createStepTicket`, `requestAiSuggestion`, `applyAiSuggestion` | `onb_step, tkt_ticket, shared_ai_suggestion` | `Modules/Onboarding/Features (Assignment)`; `Modules/Assistant`; S04, S08 | `INT-ONB-024` PLANNED |
| US-ONB-25 | Must · 5 · P1 | UC-ONB-16 | AC-UC-ONB-16 | P-ONB-03, 10, 12 | Assignment & Outcomes | `createOutcome`, `completeOutcome`, `reopenOutcome` | `onb_outcome, onb_outcome_ack` | `Modules/Onboarding/Features (Outcomes)`; S02 | `INT-ONB-025` PLANNED |
| US-ONB-26 | Should · 3 · P2 | UC-ONB-16 | AC-UC-ONB-16 | P-ONB-03, 10, 12 | Assignment & Outcomes | `acknowledgeOutcome` | `onb_outcome, onb_outcome_ack` | `Modules/Onboarding/Features (Outcomes)`; S02 | `INT-ONB-026` PLANNED |
| US-ONB-27 | Must · 3 · P1 | UC-ONB-13 | AC-UC-ONB-13 | P-ONB-03 (D-ONB-01) | Onboarding Planning | `createPrepTask`, `updatePrepTask` | `onb_prep_task, onb_prep_note` | `Modules/Onboarding/Features (Preparation)`; S02 | `INT-ONB-027` PLANNED |
| US-ONB-28 | Should · 3 · P2 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-15 | P-ONB-03 | Onboarding Planning | `listLibraryItems`, `uploadLibraryItem`, `listExportedDocuments` | `onb_library_item, shared_file_object` | `Modules/Onboarding/Features (Library)`; S01, S07 | `INT-ONB-028` PLANNED |
| US-ONB-29 | Must · 5 · P1 | UC-ONB-13, UC-ONB-02 | AC-UC-ONB-13 | P-ONB-02, 03 | Onboarding Planning | `publishProcess` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S03 | `INT-ONB-029` PLANNED |
| US-ONB-30 | Could · 5 · P2 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-13 | P-ONB-03 (AI suggestion block) | AI Gateway | `requestAiSuggestion` | `shared_ai_suggestion` | `Modules/Assistant`; S08 | `INT-ONB-030` PLANNED |
| US-ONB-31 | Should · 5 · P2 | UC-ONB-18 | AC-UC-ONB-18 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `listTrackMessages`, `postTrackMessage`, `pinTrackMessage` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S01, S06, S02 | `INT-ONB-031` PLANNED |
| US-ONB-32 | Won't (V1) · 5 | UC-ONB-18 | AC-UC-ONB-18 | n/a | n/a | n/a — Won't V1 (Q-27) | n/a | n/a | `INT-ONB-032` PLANNED |
| US-ONB-33 | Should · 3 · P1 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-13 | P-ONB-03 (AI suggestion block) | AI Gateway | `requestAiSuggestion`, `applyAiSuggestion` | `shared_ai_suggestion` | `Modules/Assistant`; S08 | `INT-ONB-033` PLANNED |
| US-ONB-34 | Must · 3 · P1 | UC-ONB-11 | AC-UC-ONB-11 | P-ONB-02, 03 | Onboarding Planning | `changeProcessStartDate` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S03 | `INT-ONB-034` PLANNED |
| US-ONB-40 | Could · 3 · P3 | UC-ONB-12 | AC-UC-ONB-12 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `closeCase` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S02 | `INT-ONB-035` PLANNED |
| US-ONB-41 | Must · 5 · P1 | UC-ONB-13, UC-ONB-03, UC-ONB-14, UC-ONB-10 | AC-UC-ONB-10 | P-ONB-02, 03; P-ONB-09, 10; P-ONB-01, 04, 11 | Onboarding Planning, Ticket Platform (M3), Messaging & Mail, Due & Time Status | `listProcesses`, `getProcess`, `listMyTickets`, `getReadinessBoard` | `onb_process, onb_process_person, onb_case, tkt_ticket, shared_asset_ledger, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Processes)`; `Modules/TicketManagement/Features (ExecutionTickets)`; `Modules/Onboarding/Features (Tracking)`; S01 | `INT-ONB-036` PLANNED |

## Quality/NFR traceability

| Requirement | ADR | C4 Component | API / Module | Implementation Mechanism | Verification |
|---|---|---|---|---|---|
| NFR-PERF-01 OCR ≤ 15 s | ADR-007 | AI Gateway | `uploadDocument`; `OcrQueueJob` | Timeout 15 s, runs in the background, manual entry when it takes too long | `PERF-ONB-001` PLANNED |
| NFR-PERF-02 list ≤ 2 s P95 | ADR-004, 013 | Persistence | `listProcesses`, `getReadinessBoard` | Projection `AsNoTracking`, index `due_at` partial, paging | `PERF-ONB-002` PLANNED |
| NFR-PERF-03 publish ≤ 5 s | ADR-013, 014 | Onboarding Planning | `publishProcess` | One transaction, tickets created in a batch, no external HTTP call inside the transaction | `PERF-ONB-003` PLANNED |
| NFR-TIME-01 `timeStatus` ≤ 1 minute | ADR-006 | Due & Time Status | every response with `TimeInfo` | Calculated on read with the server `IClock` ; no status column is stored | `UNIT-TIME-001…010` PLANNED |
| NFR-SEC-01 encryption at rest | ADR-008 | Case Documents | `IFileStorage` | Encryption in the file storage; short-lived signed URLs | `SEC-ONB-001` PLANNED |
| NFR-SEC-02 role + scope | ADR-014, 016 | Identity & Access | `AuthorizationBehavior` | `x-roles`, `x-scope` → policy; 403 test for each operation | `INT-AUTHZ-ONB-*` PLANNED |
| NFR-SEC-03 log of photo views | ADR-008 | Case Documents | `getDocumentReview` | Writes `shared_audit_log` each time a photo URL is issued | `INT-ONB-AUDIT-001` PLANNED |
| NFR-SEC-04 temporary account | ADR-016 | Identity & Access | `Platform/HRM.Platform.Infrastructure/Identity` | HRM account, sign-in with a one-time code, scope `Own` | `SEC-ONB-002` PLANNED |
| NFR-SEC-05 links without personal data | — | Messaging & Mail | `sendMail` | The link contains only the route; sign-in required | `UNIT-MAIL-001` PLANNED |
| NFR-PDP-01 consent record | — | New-hire Portal | `recordConsent` | `onb_consent` stores version, content hash, time | `INT-ONB-PDP-001` PLANNED |
| NFR-AI-01, 02, 06 | ADR-007 | AI Gateway | `requestAiSuggestion`, `applyAiSuggestion` | Masks data, logs model/version, runs with the permissions of the user | `INT-AI-001…003` PLANNED |
| NFR-AI-05 fallback | ADR-007 | AI Gateway | every AI feature | Timeout with manual entry as fallback | `INT-AI-004` PLANNED |
| NFR-AVAIL-02 reminders survive a restart | ADR-015 | Due & Time Status | `ReminderScanJob` | State in `shared_reminder_log`; Redis lock | `INT-JOB-001` PLANNED |
| NFR-AUD-01, 02 | ADR-013 | Audit Log | `AuditInterceptor` | Append-only table; the DB permission has no UPDATE/DELETE | `INT-AUDIT-001` PLANNED |
| NFR-UX-01, 03, NFR-ACC-001 | ADR-001 | React SPA | `components/hrm` | HRM tokens, states with icon + text, `dd/mm/yyyy` | `E2E-ONB-001` PLANNED |

## Conformance

All 61 operations in [openapi.yaml](../api/openapi.yaml) appear at least once in the API column through the owning user story; the full table operation → owner is in [03-api-traceability](../architecture/uml/03-api-traceability.md) and [07-folder-structure section 6](../07-folder-structure.md#6-api--folders-ownership). When an operation is added or changed, update the contract, this table, and the integration tests together.

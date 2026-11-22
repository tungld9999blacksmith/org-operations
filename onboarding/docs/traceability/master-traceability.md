# Master Traceability Matrix — HRM · Onboarding V1

> Design status: TARGET V1
> Test status: chưa có mã backend; mọi mã kiểm chứng (`INT-*`, `UNIT-*`, `PERF-*`, `SEC-*`, `E2E-*`) là PLANNED tới khi có bằng chứng chạy trong CI (ADR-017)

## Functional traceability

Mỗi user story một dòng: requirement → use case → acceptance criteria → màn hình → component C3 → API → bảng → module mã nguồn và mẫu runtime (S01…, xem [API traceability](../architecture/uml/03-api-traceability.md)) → kiểm chứng.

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
| US-ONB-24 | Must · 8 · P1 | UC-ONB-15, UC-ONB-13 | AC-UC-ONB-15 | P-ONB-03 (D-ONB-03, M-ONB-04); P-ONB-03 (khối Gợi ý của AI) | Assignment & Outcomes, AI Gateway | `createStepTicket`, `requestAiSuggestion`, `applyAiSuggestion` | `onb_step, tkt_ticket, shared_ai_suggestion` | `Modules/Onboarding/Features (Assignment)`; `Modules/Assistant`; S04, S08 | `INT-ONB-024` PLANNED |
| US-ONB-25 | Must · 5 · P1 | UC-ONB-16 | AC-UC-ONB-16 | P-ONB-03, 10, 12 | Assignment & Outcomes | `createOutcome`, `completeOutcome`, `reopenOutcome` | `onb_outcome, onb_outcome_ack` | `Modules/Onboarding/Features (Outcomes)`; S02 | `INT-ONB-025` PLANNED |
| US-ONB-26 | Should · 3 · P2 | UC-ONB-16 | AC-UC-ONB-16 | P-ONB-03, 10, 12 | Assignment & Outcomes | `acknowledgeOutcome` | `onb_outcome, onb_outcome_ack` | `Modules/Onboarding/Features (Outcomes)`; S02 | `INT-ONB-026` PLANNED |
| US-ONB-27 | Must · 3 · P1 | UC-ONB-13 | AC-UC-ONB-13 | P-ONB-03 (D-ONB-01) | Onboarding Planning | `createPrepTask`, `updatePrepTask` | `onb_prep_task, onb_prep_note` | `Modules/Onboarding/Features (Preparation)`; S02 | `INT-ONB-027` PLANNED |
| US-ONB-28 | Should · 3 · P2 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-15 | P-ONB-03 | Onboarding Planning | `listLibraryItems`, `uploadLibraryItem`, `listExportedDocuments` | `onb_library_item, shared_file_object` | `Modules/Onboarding/Features (Library)`; S01, S07 | `INT-ONB-028` PLANNED |
| US-ONB-29 | Must · 5 · P1 | UC-ONB-13, UC-ONB-02 | AC-UC-ONB-13 | P-ONB-02, 03 | Onboarding Planning | `publishProcess` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S03 | `INT-ONB-029` PLANNED |
| US-ONB-30 | Could · 5 · P2 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-13 | P-ONB-03 (khối Gợi ý của AI) | AI Gateway | `requestAiSuggestion` | `shared_ai_suggestion` | `Modules/Assistant`; S08 | `INT-ONB-030` PLANNED |
| US-ONB-31 | Should · 5 · P2 | UC-ONB-18 | AC-UC-ONB-18 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `listTrackMessages`, `postTrackMessage`, `pinTrackMessage` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S01, S06, S02 | `INT-ONB-031` PLANNED |
| US-ONB-32 | Won't (V1) · 5 | UC-ONB-18 | AC-UC-ONB-18 | n/a | n/a | n/a — Won't V1 (Q-27) | n/a | n/a | `INT-ONB-032` PLANNED |
| US-ONB-33 | Should · 3 · P1 | UC-ONB-13, UC-ONB-15 | AC-UC-ONB-13 | P-ONB-03 (khối Gợi ý của AI) | AI Gateway | `requestAiSuggestion`, `applyAiSuggestion` | `shared_ai_suggestion` | `Modules/Assistant`; S08 | `INT-ONB-033` PLANNED |
| US-ONB-34 | Must · 3 · P1 | UC-ONB-11 | AC-UC-ONB-11 | P-ONB-02, 03 | Onboarding Planning | `changeProcessStartDate` | `onb_process, onb_process_person, onb_case` | `Modules/Onboarding/Features (Processes)`; S03 | `INT-ONB-034` PLANNED |
| US-ONB-40 | Could · 3 · P3 | UC-ONB-12 | AC-UC-ONB-12 | P-ONB-01, 04, 11 | Messaging & Mail, Due & Time Status | `closeCase` | `onb_case, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Tracking)`; S02 | `INT-ONB-035` PLANNED |
| US-ONB-41 | Must · 5 · P1 | UC-ONB-13, UC-ONB-03, UC-ONB-14, UC-ONB-10 | AC-UC-ONB-10 | P-ONB-02, 03; P-ONB-09, 10; P-ONB-01, 04, 11 | Onboarding Planning, Ticket Platform (M3), Messaging & Mail, Due & Time Status | `listProcesses`, `getProcess`, `listMyTickets`, `getReadinessBoard` | `onb_process, onb_process_person, onb_case, tkt_ticket, shared_asset_ledger, onb_track_message, shared_reminder_log` | `Modules/Onboarding/Features (Processes)`; `Modules/TicketManagement/Features (ExecutionTickets)`; `Modules/Onboarding/Features (Tracking)`; S01 | `INT-ONB-036` PLANNED |

## Quality/NFR traceability

| Requirement | ADR | C4 Component | API / Module | Implementation Mechanism | Verification |
|---|---|---|---|---|---|
| NFR-PERF-01 OCR ≤ 15 s | ADR-007 | AI Gateway | `uploadDocument`; `OcrQueueJob` | Timeout 15 s, chạy nền, quá hạn thì nhập tay | `PERF-ONB-001` PLANNED |
| NFR-PERF-02 danh sách ≤ 2 s P95 | ADR-004, 013 | Persistence | `listProcesses`, `getReadinessBoard` | Projection `AsNoTracking`, index `due_at` một phần, phân trang | `PERF-ONB-002` PLANNED |
| NFR-PERF-03 phát hành ≤ 5 s | ADR-013, 014 | Onboarding Planning | `publishProcess` | Một transaction, tạo ticket theo lô, không gọi HTTP ngoài trong transaction | `PERF-ONB-003` PLANNED |
| NFR-TIME-01 `timeStatus` ≤ 1 phút | ADR-006 | Due & Time Status | mọi phản hồi có `TimeInfo` | Tính khi đọc bằng `IClock` máy chủ; không lưu cột trạng thái | `UNIT-TIME-001…010` PLANNED |
| NFR-SEC-01 mã hoá at rest | ADR-008 | Case Documents | `IFileStorage` | Mã hoá phía kho tệp; URL ký ngắn hạn | `SEC-ONB-001` PLANNED |
| NFR-SEC-02 vai trò + phạm vi | ADR-014, 016 | Identity & Access | `AuthorizationBehavior` | `x-roles`, `x-scope` → policy; test 403 mỗi operation | `INT-AUTHZ-ONB-*` PLANNED |
| NFR-SEC-03 log xem ảnh | ADR-008 | Case Documents | `getDocumentReview` | Ghi `shared_audit_log` mỗi lần cấp URL ảnh | `INT-ONB-AUDIT-001` PLANNED |
| NFR-SEC-04 tài khoản tạm | ADR-016 | Identity & Access | `Platform/HRM.Platform.Infrastructure/Identity` | Tài khoản HRM, đăng nhập mã một lần, phạm vi `Own` | `SEC-ONB-002` PLANNED |
| NFR-SEC-05 link không chứa dữ liệu cá nhân | — | Messaging & Mail | `sendMail` | Link chỉ chứa route; phải đăng nhập | `UNIT-MAIL-001` PLANNED |
| NFR-PDP-01 bản ghi đồng ý | — | New-hire Portal | `recordConsent` | `onb_consent` lưu phiên bản, hash nội dung, thời điểm | `INT-ONB-PDP-001` PLANNED |
| NFR-AI-01, 02, 06 | ADR-007 | AI Gateway | `requestAiSuggestion`, `applyAiSuggestion` | Che dữ liệu, log model/phiên bản, chạy với quyền người dùng | `INT-AI-001…003` PLANNED |
| NFR-AI-05 fallback | ADR-007 | AI Gateway | mọi tính năng AI | Timeout có fallback nhập tay | `INT-AI-004` PLANNED |
| NFR-AVAIL-02 nhắc không mất khi restart | ADR-015 | Due & Time Status | `ReminderScanJob` | Trạng thái ở `shared_reminder_log`; khoá Redis | `INT-JOB-001` PLANNED |
| NFR-AUD-01, 02 | ADR-013 | Audit Log | `AuditInterceptor` | Bảng chỉ thêm; quyền DB không có UPDATE/DELETE | `INT-AUDIT-001` PLANNED |
| NFR-UX-01, 03, NFR-ACC-001 | ADR-001 | React SPA | `components/hrm` | Token HRM, trạng thái icon + chữ, `dd/mm/yyyy` | `E2E-ONB-001` PLANNED |

## Conformance

Cả 61 operation trong [openapi.yaml](../api/openapi.yaml) xuất hiện ít nhất một lần ở cột API qua user story sở hữu; bảng đầy đủ operation → owner nằm ở [03-api-traceability](../architecture/uml/03-api-traceability.md) và [07-folder-structure mục 6](../07-folder-structure.md#6-api-to-folder-ownership). Khi thêm hoặc đổi operation: cập nhật hợp đồng, bảng này và test tích hợp cùng lúc.

# API Design Traceability

> Design status: TARGET V1
>
> Implementation status: NOT STARTED (backend); frontend PROTOTYPE ONLY

Every API operation maps to an owning module, Application request (ADR-014), authorization rule, and sequence pattern. Roles come from `x-roles` in [openapi.yaml](../../api/openapi.yaml).

| API operation | Use case | User story | Application owner | Authorization | Sequence |
|---|---|---|---|---|---|
| `calculateEarliestLastWorkingDay` | UC-OFB-01 | US-OFB-01 | `HRM.Offboarding` · `CalculateEarliestLastWorkingDayQuery` (Resignations) | `LEAVER`, `OFB_HR`, `LINE_MANAGER`; scope `own | team | all` | S01 |
| `createResignationRequest` | UC-OFB-01 | US-OFB-01 | `HRM.Offboarding` · `CreateResignationRequestCommand` (Resignations) | `LEAVER`, `OFB_HR`; scope `own | on behalf (HR, with basis)` | S02 |
| `getResignationRequest` | UC-OFB-01 | US-OFB-02 | `HRM.Offboarding` · `GetResignationRequestQuery` (Resignations) | `LEAVER`, `LINE_MANAGER`, `APPROVER`, `OFB_HR`; scope `own | step | all` | S01 |
| `decideResignationRequest` | UC-OFB-01 | US-OFB-02 | `HRM.Offboarding` · `DecideResignationRequestCommand` (Resignations) | `LINE_MANAGER`, `APPROVER`, `OFB_HR`; scope `step` | S02 |
| `withdrawResignationRequest` | UC-OFB-01 | US-OFB-13 | `HRM.Offboarding` · `WithdrawResignationRequestCommand` (Resignations) | `LEAVER`, `OFB_HR`; scope `own | all` | S02 |
| `listOffboardings` | UC-OFB-14 | US-OFB-10, 21 | `HRM.Offboarding` · `ListOffboardingsQuery` (Cases) | `OFB_HR` | S01 |
| `createOffboarding` | UC-OFB-02, 10 | US-OFB-14, 03 | `HRM.Offboarding` · `CreateOffboardingCommand` (Cases) | `OFB_HR` | S03 |
| `getOffboarding` | UC-OFB-10 | US-OFB-14, 21 | `HRM.Offboarding` · `GetOffboardingQuery` (Cases) | `OFB_HR` | S01 |
| `updateOffboarding` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `UpdateOffboardingCommand` (Cases) | `OFB_HR` | S02 |
| `changeLastWorkingDay` | UC-OFB-15 | US-OFB-22 | `HRM.Offboarding` · `ChangeLastWorkingDayCommand` (Cases) | `OFB_HR` | S04 |
| `publishOffboarding` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `PublishOffboardingCommand` (Cases) | `OFB_HR` | S03 |
| `closeOffboarding` | UC-OFB-09 | US-OFB-23 | `HRM.Offboarding` · `CloseOffboardingCommand` (Cases) | `OFB_HR` | S02 |
| `addLeavers` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `AddLeaversCommand` (Cases) | `OFB_HR` | S02 |
| `updateLeaver` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `UpdateLeaverCommand` (Cases) | `OFB_HR` | S02 |
| `createOffboardingStep` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `CreateOffboardingStepCommand` (Steps) | `OFB_HR` | S02 |
| `updateOffboardingStep` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `UpdateOffboardingStepCommand` (Steps) | `OFB_HR` | S02 |
| `deleteOffboardingStep` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `DeleteOffboardingStepCommand` (Steps) | `OFB_HR` | S02 |
| `assignOffboardingStep` | UC-OFB-11 | US-OFB-15 | `HRM.Offboarding` · `AssignOffboardingStepCommand` (Steps) | `OFB_HR` | S02 |
| `createOffboardingStepTicket` | UC-OFB-11 | US-OFB-15 | `HRM.Offboarding` · `CreateOffboardingStepTicketCommand` (Steps) | `OFB_HR` | S02 |
| `createOffboardingOutcome` | UC-OFB-12 | US-OFB-16 | `HRM.Offboarding` · `CreateOffboardingOutcomeCommand` (Outcomes) | `OFB_HR` | S02 |
| `completeOffboardingOutcome` | UC-OFB-12 | US-OFB-16 | `HRM.Offboarding` · `CompleteOffboardingOutcomeCommand` (Outcomes) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | own | dept | all` | S02 |
| `reopenOffboardingOutcome` | UC-OFB-12 | US-OFB-16 | `HRM.Offboarding` · `ReopenOffboardingOutcomeCommand` (Outcomes) | `OFB_HR` | S02 |
| `createOffboardingPrepTask` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `CreateOffboardingPrepTaskCommand` (Outcomes) | `OFB_HR` | S02 |
| `updateOffboardingPrepTask` | UC-OFB-10 | US-OFB-14 | `HRM.Offboarding` · `UpdateOffboardingPrepTaskCommand` (Outcomes) | `OFB_HR`, `LINE_MANAGER`, `CB_STAFF`, `SUPPORT_STAFF`; scope `assigned | all` | S02 |
| `listHandoverItems` | UC-OFB-03 | US-OFB-18 | `HRM.Offboarding` · `ListHandoverItemsQuery` (Handover) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`; scope `own | team | all` | S01 |
| `createHandoverItem` | UC-OFB-03 | US-OFB-18 | `HRM.Offboarding` · `CreateHandoverItemCommand` (Handover) | `LEAVER`, `LINE_MANAGER`; scope `own | team (on behalf)` | S02 |
| `updateHandoverItem` | UC-OFB-03 | US-OFB-18 | `HRM.Offboarding` · `UpdateHandoverItemCommand` (Handover) | `LEAVER`, `LINE_MANAGER`; scope `own | team` | S02 |
| `sendHandoverItems` | UC-OFB-03 | US-OFB-18 | `HRM.Offboarding` · `SendHandoverItemsCommand` (Handover) | `LEAVER`, `LINE_MANAGER`; scope `own | team` | S05 |
| `respondHandoverItem` | UC-OFB-03 | US-OFB-05 | `HRM.Offboarding` · `RespondHandoverItemCommand` (Handover) | `HANDOVER_RECEIVER`; scope `own items` | S05 |
| `scheduleHandoverSession` | UC-OFB-03 | US-OFB-19 | `HRM.Offboarding` · `ScheduleHandoverSessionCommand` (Handover) | `LEAVER`, `HANDOVER_RECEIVER`, `LINE_MANAGER` | S02 |
| `confirmHandoverComplete` | UC-OFB-03 | US-OFB-19 | `HRM.Offboarding` · `ConfirmHandoverCompleteCommand` (Handover) | `LINE_MANAGER`; scope `team` | S02 |
| `listReturnItems` | UC-OFB-04 | US-OFB-03, 25 | `HRM.Offboarding` · `ListReturnItemsQuery` (Recovery) | `OFB_HR`, `LEAVER`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `own | assigned | all` | S01 |
| `recordAssetReturn` | UC-OFB-04 | US-OFB-25 | `HRM.Offboarding` · `RecordAssetReturnCommand` (Recovery) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | dept` | S02 |
| `listAccessRevocations` | UC-OFB-05 | US-OFB-06, 07 | `HRM.Offboarding` · `ListAccessRevocationsQuery` (Recovery) | `OFB_HR`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | all` | S01 |
| `completeAccessRevocation` | UC-OFB-05 | US-OFB-06 | `HRM.Offboarding` · `CompleteAccessRevocationCommand` (Recovery) | `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned | dept` | S02 |
| `requestMailForwarding` | UC-OFB-05 | US-OFB-06 | `HRM.Offboarding` · `RequestMailForwardingCommand` (Recovery) | `LINE_MANAGER`; scope `team` | S02 |
| `listClearances` | UC-OFB-06 | US-OFB-08 | `HRM.Offboarding` · `ListClearancesQuery` (Clearance, Settlement, Documents) | `OFB_HR`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `assigned dept | all` | S07 |
| `submitClearance` | UC-OFB-06 | US-OFB-08 | `HRM.Offboarding` · `SubmitClearanceCommand` (Clearance, Settlement, Documents) | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `CB_STAFF`; scope `assigned dept` | S02 |
| `getSettlementInput` | UC-OFB-07 | US-OFB-09 | `HRM.Offboarding` · `GetSettlementInputQuery` (Clearance, Settlement, Documents) | `CB_STAFF`, `OFB_HR`, `LEAVER`; scope `all | own (after lock)` | S07 |
| `sendSettlementInput` | UC-OFB-07 | US-OFB-09 | `HRM.Offboarding` · `SendSettlementInputCommand` (Clearance, Settlement, Documents) | `CB_STAFF` | S06 |
| `createOffboardingDocumentDraft` | UC-OFB-07 | US-OFB-11 | `HRM.Offboarding` · `CreateOffboardingDocumentDraftCommand` (Clearance, Settlement, Documents) | `OFB_HR`, `CB_STAFF` | S02 |
| `issueOffboardingDocument` | UC-OFB-07 | US-OFB-11 | `HRM.Offboarding` · `IssueOffboardingDocumentCommand` (Clearance, Settlement, Documents) | `OFB_HR` | S02 |
| `recordDocumentSigned` | UC-OFB-07 | US-OFB-11 | `HRM.Offboarding` · `RecordDocumentSignedCommand` (Clearance, Settlement, Documents) | `OFB_HR` | S02 |
| `recordExitInterview` | UC-OFB-08 | US-OFB-12 | `HRM.Offboarding` · `RecordExitInterviewCommand` (ExitInterviews) | `OFB_HR`, `LEAVER`; scope `own | all` | S02 |
| `getExitInterviewReport` | UC-OFB-08 | US-OFB-12 | `HRM.Offboarding` · `GetExitInterviewReportQuery` (ExitInterviews) | `OFB_HR` | S07 |
| `getOffboardingTracker` | UC-OFB-13 | US-OFB-20, 21 | `HRM.Offboarding` · `GetOffboardingTrackerQuery` (Tracking) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `per role` | S07 |
| `postOffboardingTaskProgress` | UC-OFB-13 | US-OFB-20 | `HRM.Offboarding` · `PostOffboardingTaskProgressCommand` (Tracking) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`; scope `task owner` | S02 |
| `listOffboardingMessages` | UC-OFB-13 | US-OFB-20 | `HRM.Offboarding` · `ListOffboardingMessagesQuery` (Tracking) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD` | S07 |
| `postOffboardingMessage` | UC-OFB-13 | US-OFB-20, 19 | `HRM.Offboarding` · `PostOffboardingMessageCommand` (Tracking) | `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD` | S02 |
| `getMyOffboarding` | UC-OFB-13 | US-OFB-04 | `HRM.Offboarding` · `GetMyOffboardingQuery` (Portal) | `LEAVER`; scope `own` | S07 |
| `getMyHandoverInbox` | UC-OFB-03 | US-OFB-05 | `HRM.Offboarding` · `GetMyHandoverInboxQuery` (Portal) | `HANDOVER_RECEIVER`; scope `own items` | S07 |
| `listOffboardingLibrary` | UC-OFB-11 | US-OFB-24 | `HRM.Offboarding` · `ListOffboardingLibraryQuery` (Library) | `OFB_HR` | S01 |
| `listOffboardingExports` | UC-OFB-11 | US-OFB-24 | `HRM.Offboarding` · `ListOffboardingExportsQuery` (Library) | `OFB_HR` | S01 |

## S01 — Scoped read query

As in [Onboarding S01](../../../../onboarding/docs/architecture/uml/03-api-traceability.md#s01--scoped-read-query).

## S02 — Write command on one aggregate

As in [Onboarding S02](../../../../onboarding/docs/architecture/uml/03-api-traceability.md#s02--write-command-on-one-aggregate). Error codes follow [api/README](../../api/README.md#errors).

## S03 — Create or publish a case (several aggregates)

Creating a case reads the asset ledger through `IAssetLedger` and generates recovery items and the account locking schedule; publishing checks BR-OFB-19 and creates the remaining tickets through `ITicketGateway`. See [Sequence 1](02-sequence-diagrams.md#1-create-a-case-from-approved-requests--post-apiv1offboardingcases).

## S04 — LWD change recalculates every due date

See [Sequence 2](02-sequence-diagrams.md#2-change-the-lwd--post-apiv1offboardingcasescaseidlwd) and [C4 L4.1](../c4/04-code.md).

## S05 — Send and respond to a handover

```mermaid
sequenceDiagram
    actor L as Leaver
    actor R as Recipient
    participant Api as HandoverEndpoints
    participant H as SendHandoverItemsHandler / RespondHandoverItemHandler
    participant Out as Outbox
    L->>Api: POST .../handover/send {itemIds, receiverId}
    Api->>H: Send — every item must have a receiver and title
    H->>Out: inform the recipient
    Api-->>L: 200
    R->>Api: POST /offboarding/handover/{id}/response
    Api->>H: Confirm / Question / Return
    H->>Out: inform the leaver (and the manager on RETURN)
    Api-->>R: 200
```

## S06 — Send the settlement input

`sendSettlementInput`: checks that clearance is complete and every line has a source; writes `SentAt` and one outbox line; `OutboxJob` may call `IPayrollExport` (SFTP file in V1) after commit, with limited retries; errors are reported to C&B.

## S07 — Query with privacy filtering

```mermaid
sequenceDiagram
    actor U as Any party
    participant Api as TrackerEndpoints / MyOffboardingEndpoints / ClearanceEndpoints
    participant Auth as AuthorizationBehavior
    participant Q as XxxQueryHandler
    participant Priv as PrivacyBehavior
    U->>Api: GET
    Api->>Auth: Send(query)
    Auth->>Q: Handle
    Q-->>Priv: DTO [Sensitive]
    Priv->>Priv: remove debts, settlement, exit interview, internal messages by role
    Priv-->>Api: filtered DTO
    Api-->>U: 200 OK
```

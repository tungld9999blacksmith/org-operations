namespace HRM.Offboarding.Common.Responses;

// Response bodies, matching the schemas in offboarding/docs/api/openapi.yaml.

internal sealed record EarliestLwdResponse(
    ContractType ContractType, int NoticeDays, NoticeUnit NoticeUnit, DateOnly EarliestLwd, bool? DesiredDateOk, string Rule);

internal sealed record ResignationResponse(
    long Id, ActorResponse Employee, ResignationReason ReasonCode, DateOnly DesiredLwd, DateOnly EarliestLwd, DateOnly? ApprovedLwd,
    ResignationStatus Status, string? CurrentStep, ResignationContextResponse? Context);

/// <param name="AiSummary">Always null in V1: no AI feature writes it yet.</param>
internal sealed record ResignationContextResponse(
    int OpenTasks, int Assets, decimal RemainingLeaveDays, int TrainingCommitments, string? AiSummary);

internal sealed record CaseSummaryResponse(
    long Id, string Code, string Name, OffboardingType Type, ResignationReason ReasonCode, DateOnly LastWorkingDay, int WorkingDaysToLwd,
    int LeaverCount, int OutcomesDone, int OutcomesTotal, int AcceptedTickets, int TotalTickets, int OverdueSteps, DateOnly PaymentDueDate,
    OffboardingStatus Status);

internal sealed record CasePageResponse(IReadOnlyList<CaseSummaryResponse> Items, PageMeta Meta);

internal sealed record CaseDetailResponse(
    long Id, string Code, string Name, OffboardingType Type, ResignationReason ReasonCode, DateOnly LastWorkingDay, int WorkingDaysToLwd,
    int LeaverCount, int OutcomesDone, int OutcomesTotal, int AcceptedTickets, int TotalTickets, int OverdueSteps, DateOnly PaymentDueDate,
    OffboardingStatus Status, IReadOnlyList<LeaverResponse> Leavers, IReadOnlyList<OffboardingStepResponse> Steps,
    IReadOnlyList<OffboardingPrepTaskResponse> PrepTasks, int Version);

internal sealed record LwdChangeResponse(CaseDetailResponse Case, IReadOnlyList<LwdBusyAssigneeResponse> BusyAssignees);

internal sealed record LwdBusyAssigneeResponse(long StepId, string Name);

internal sealed record LeaverResponse(
    long Id, string Name, string? JobTitle, string? Department, string? Manager, ContractType ContractType, DateOnly EarliestLwd, string NoticeText,
    LeaverSource Source, bool Complete);

internal sealed record OffboardingStepResponse(
    long Id, string Title, OffboardingPhase Phase, int LwdOffset, string? StartTime, string? EndTime, string? Location, string? Owner,
    StepOwnerStatus OwnerStatus, long? TicketId, IReadOnlyList<OffboardingOutcomeResponse> Outcomes, DateTimeOffset DueAt, TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

internal sealed record OffboardingTicketResponse(
    long Id, string Code, TicketStatus Status, string? Assignee, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record OffboardingOutcomeResponse(
    long Id, string Text, string? Assignee, bool Done, ActorResponse? CompletedBy, bool OnBehalf, DateTimeOffset DueAt, TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

internal sealed record OffboardingPrepTaskResponse(
    long Id, string Text, string? Assignee, bool Done, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record HandoverListResponse(
    IReadOnlyList<HandoverItemResponse> Items, IReadOnlyList<HandoverSessionResponse> Sessions, DateTimeOffset? ManagerConfirmedAt);

internal sealed record HandoverItemResponse(
    long Id, HandoverKind Kind, string Title, ActorResponse Receiver, string? Details, string? Link, HandoverStatus Status, string? Question,
    string? ReturnReason, DateTimeOffset? RespondedAt, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record HandoverSessionResponse(
    long Id, ActorResponse Receiver, DateTimeOffset StartAt, DateTimeOffset EndAt, string? Place, string? Topic, SessionStatus Status);

internal sealed record ReturnListResponse(IReadOnlyList<ReturnItemResponse> Items);

internal sealed record ReturnItemResponse(
    long Id, string AssetKind, string? AssetCode, ActorResponse? AddedManuallyBy, long? TicketId, ReturnStatus Status, ReturnCondition? Condition,
    ActorResponse? ReceivedBy, DateTimeOffset? ReceivedAt, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record AccessListResponse(IReadOnlyList<AccessRevocationResponse> Items);

internal sealed record AccessRevocationResponse(
    long Id, string System, string? Account, DateTimeOffset ScheduledAt, DateTimeOffset? DoneAt, ActorResponse? DoneBy, DateOnly? ForwardingUntil,
    DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record ClearanceListResponse(IReadOnlyList<ClearanceResponse> Items);

internal sealed record ClearanceResponse(
    long Id, string Department, ClearanceStatus Status, long? Amount, string? Basis, bool Disputed, ActorResponse? RespondedBy, DateTimeOffset DueAt,
    TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record SettlementInputResponse(
    long LeaverId, DateOnly LastWorkingDay, DateOnly PaymentDueDate, IReadOnlyList<SettlementLineResponse> Lines, DateTimeOffset? LockedAt,
    DateTimeOffset? SentAt);

internal sealed record SettlementLineResponse(SettlementLineKind Kind, decimal Value, string Unit, string Source);

internal sealed record OffboardingDocumentResponse(
    long Id, OffboardingDocType DocType, OffboardingDocStatus Status, bool AiGenerated, string Body, DateTimeOffset? IssuedAt, long? SignedFileId);

internal sealed record ExitInterviewStatusResponse(ExitInterviewResult Status, DateTimeOffset RecordedAt);

internal sealed record ExitReportResponse(string Period, IReadOnlyList<ExitReportGroupResponse> Groups);

internal sealed record ExitReportGroupResponse(string Group, int Count, IReadOnlyList<string> TopReasons);

internal sealed record TrackerResponse(
    long CaseId, DateOnly LastWorkingDay, IReadOnlyList<TrackerPhaseResponse> Phases, IReadOnlyList<string> Pinned);

internal sealed record TrackerPhaseResponse(string Name, int Done, int Total, int Overdue, IReadOnlyList<TrackerTaskResponse> Tasks);

internal sealed record TrackerTaskResponse(
    string Code, string Title, string Owner, TrackerStatus Status, int Percent, string? Result, string? DisplayLabel, DateTimeOffset DueAt,
    TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record CaseMessagePageResponse(IReadOnlyList<CaseMessageResponse> Items, PageMeta Meta);

internal sealed record CaseMessageResponse(
    long Id, MessageChannel Channel, ActorResponse Author, string Text, string? TaskCode, DateTimeOffset CreatedAt);

internal sealed record LeaverHomeResponse(
    DateOnly LastWorkingDay, int WorkingDaysLeft, IReadOnlyList<LeaverTodoResponse> Todos, IReadOnlyList<HandoverItemResponse> Handover,
    IReadOnlyList<ReturnItemResponse> Returns, IReadOnlyList<ClearanceResponse> Clearance, IReadOnlyList<OffboardingDocumentResponse> Documents,
    SettlementInputResponse? Settlement);

internal sealed record LeaverTodoResponse(
    long Id, string Title, bool Done, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record ReceiverHomeResponse(
    IReadOnlyList<HandoverItemResponse> Items, IReadOnlyList<HandoverSessionResponse> Sessions, IReadOnlyList<RightTransferResponse> RightsToTransfer);

internal sealed record RightTransferResponse(string System, string Right, DateTimeOffset At);

internal sealed record OffboardingLibraryResponse(IReadOnlyList<OffboardingLibraryItemResponse> Items);

internal sealed record OffboardingLibraryItemResponse(
    long Id, LibraryKind Kind, string Name, string DocType, ActorResponse CreatedBy, bool AiGenerated, DateTimeOffset CreatedAt);

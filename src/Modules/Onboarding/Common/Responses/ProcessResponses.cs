using HRM.Onboarding.Domain;
using HRM.ProcessKernel;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common.Responses;

// The shape matches the schemas in openapi.yaml (ProcessPage, ProcessDetail, Step, PrepTask…).
// Enums are written by API name (SNAKE_UPPER) thanks to JsonStringEnumConverter in HRM.Api.

internal sealed record ProcessPageResponse(IReadOnlyList<ProcessSummaryResponse> Items, PageMeta Meta);

internal sealed record ProcessSummaryResponse(
    long Id,
    string Code,
    string Name,
    ProcessType Type,
    DateOnly StartDate,
    ProcessStatus Status,
    int PeopleCount,
    int StepCount,
    int AcceptedTickets,
    int TotalTickets,
    int OverdueSteps,
    DateTimeOffset UpdatedAt);

internal sealed record ProcessDetailResponse(
    long Id,
    string Code,
    string Name,
    ProcessType Type,
    DateOnly StartDate,
    ProcessStatus Status,
    int PeopleCount,
    int StepCount,
    int AcceptedTickets,
    int TotalTickets,
    int OverdueSteps,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<ProcessPersonResponse> People,
    IReadOnlyList<StepResponse> Steps,
    IReadOnlyList<PrepTaskResponse> PrepTasks,
    int Version);

internal sealed record StartDateChangeResponse(
    ProcessDetailResponse Process,
    IReadOnlyList<BusyAssigneeResponse> BusyAssignees);

/// <summary>Assignees who are busy at the new time of their step after D0 changed (AC-UC-ONB-11).</summary>
internal sealed record BusyAssigneeResponse(long StepId, long UserId, string Name);

internal sealed record PeopleImportResponse(
    IReadOnlyList<ProcessPersonResponse> Added,
    IReadOnlyList<SkippedRowResponse> Skipped,
    IReadOnlyList<string> LowConfidenceFields);

internal sealed record SkippedRowResponse(int Row, string Reason);

internal sealed record ProcessPersonResponse(
    long Id,
    string FullName,
    string? Email,
    string? Phone,
    string? JobTitle,
    long? DepartmentId,
    string? Department,
    long? ManagerId,
    string? Manager,
    PersonSource Source,
    PersonStatus Status,
    string? RemovedReason,
    long? CaseId,
    bool Complete);

internal sealed record StepResponse(
    long Id,
    string Title,
    StepPhase Phase,
    int DayOffset,
    string? StartTime,
    string? EndTime,
    bool DeadlineOnly,
    string? Location,
    string? NewHireAction,
    OwnerMode? OwnerMode,
    string? Owner,
    StepOwnerStatus OwnerStatus,
    string? DeclineReason,
    long? TicketId,
    bool HasVariants,
    IReadOnlyList<StepVariantResponse> Variants,
    IReadOnlyList<OutcomeResponse> Outcomes,
    IReadOnlyList<long> DocumentIds,
    DateTimeOffset DueAt,
    TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

internal sealed record StepVariantResponse(long PersonId, VariantKind Kind, string Value);

internal sealed record PrepTaskResponse(
    long Id,
    string Text,
    PrepAssigneeType AssigneeType,
    string? AssigneeRef,
    string? Assignee,
    bool Done,
    ActorResponse? DoneBy,
    string? NotApplicableReason,
    long? StepId,
    DateTimeOffset? DueAt,
    TimeStatus? TimeStatus,
    DateTimeOffset? CompletedAt,
    IReadOnlyList<string> Notes);

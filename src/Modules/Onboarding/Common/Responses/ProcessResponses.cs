using HRM.Onboarding.Domain;
using HRM.ProcessKernel;

namespace HRM.Onboarding.Common.Responses;

// Hình dạng khớp các schema trong openapi.yaml (ProcessPage, ProcessDetail, Step, PrepTask…).
// Enum được ghi theo tên API (SNAKE_UPPER) nhờ JsonStringEnumConverter ở HRM.Api.

internal sealed record PageMeta(int Page, int PageSize, int TotalItems, int TotalPages);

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

/// <summary>Người được giao đang bận khi đổi D0 (BR-ONB-17, cần lịch rảnh của Sprint 3). Hiện luôn rỗng.</summary>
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
    string? JobTitle,
    long? DepartmentId,
    long? ManagerId,
    PersonSource Source,
    PersonStatus Status,
    string? RemovedReason,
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
    bool HasVariants,
    IReadOnlyList<StepVariantResponse> Variants,
    DateTimeOffset DueAt,
    TimeStatus TimeStatus);

internal sealed record StepVariantResponse(long PersonId, VariantKind Kind, string Value);

internal sealed record PrepTaskResponse(
    long Id,
    string Text,
    PrepAssigneeType AssigneeType,
    string? AssigneeRef,
    bool Done,
    long? DoneBy,
    string? NotApplicableReason,
    long? StepId,
    DateTimeOffset? DueAt,
    TimeStatus? TimeStatus,
    IReadOnlyList<string> Notes);

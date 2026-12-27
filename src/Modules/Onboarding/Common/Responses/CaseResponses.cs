using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common.Responses;

internal sealed record CaseDetailResponse(
    long Id,
    CaseStatus Status,
    ProcessPersonResponse Person,
    long ProcessId,
    DateOnly StartDate,
    IReadOnlyList<CasePhaseResponse> Phases,
    IReadOnlyList<CaseItemResponse> Items,
    IReadOnlyList<string> Pinned,
    DateOnly? ProbationEndDate,
    DateOnly? ProbationReviewDate);

internal sealed record CasePhaseResponse(string Name, int Done, int Total, int Overdue);

internal sealed record CaseItemResponse(
    string Code, string Title, string Phase, string? Party, string Status, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

internal sealed record ReadinessBoardResponse(IReadOnlyList<BoardCaseResponse> Cases, IReadOnlyList<OverdueItemResponse> OverdueItems);

internal sealed record BoardCaseResponse(long CaseId, string Name, DateOnly StartDate, bool ReadyDay1, IReadOnlyList<string> OpenConditions);

internal sealed record OverdueItemResponse(
    WorkItemKind Kind, long Ref, string Title, string? Holder, string ProcessName, DateTimeOffset DueAt, TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

internal sealed record MessagePageResponse(IReadOnlyList<TrackMessageResponse> Items, PageMeta Meta);

internal sealed record TrackMessageResponse(
    long Id, MessageChannel Channel, ActorResponse Author, string Text, string? ItemCode, bool Pinned, DateTimeOffset CreatedAt)
{
    public static TrackMessageResponse From(TrackMessage message) => new(
        message.Id, message.Channel, new ActorResponse(message.AuthorId, message.AuthorName, message.AuthorRole), message.Text, message.ItemCode,
        message.PinnedAt is not null, message.CreatedAt);
}

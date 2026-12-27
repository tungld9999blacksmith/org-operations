namespace HRM.TicketManagement.Interfaces;

// Shapes of ExecutionTicket and Outcome in openapi.yaml. Outcome is shared with Onboarding, which owns the data.

public sealed record ExecutionTicketPageResponse(IReadOnlyList<ExecutionTicketResponse> Items, PageMeta Meta);

public sealed record ExecutionTicketResponse(
    long Id,
    string Code,
    string Title,
    string ProcessName,
    long? StepId,
    TicketStatus Status,
    TicketKind Kind,
    string? Assignee,
    string? Department,
    DateTimeOffset? AcceptDueAt,
    string? When,
    string? Place,
    string Description,
    IReadOnlyList<TicketPersonResponse> People,
    IReadOnlyList<OutcomeResponse> Outcomes,
    IReadOnlyList<TicketHistoryResponse> History,
    DateTimeOffset DueAt,
    TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

public sealed record TicketPersonResponse(long PersonId, string Name, string? JobTitle, string? Value, string? AssetCode);

public sealed record TicketHistoryResponse(string? Actor, string Action, string? Note, DateTimeOffset At);

public sealed record OutcomeResponse(
    long Id,
    string Text,
    string AssigneeType,
    string? Assignee,
    bool Done,
    ActorResponse? CompletedBy,
    bool OnBehalf,
    string? Result,
    IReadOnlyList<AcknowledgementResponse> Acknowledgements,
    DateTimeOffset DueAt,
    TimeStatus TimeStatus,
    DateTimeOffset? CompletedAt);

public sealed record ActorResponse(long UserId, string? Name, string? Role);

public sealed record AcknowledgementResponse(long PersonId, string Name, DateTimeOffset AcknowledgedAt);

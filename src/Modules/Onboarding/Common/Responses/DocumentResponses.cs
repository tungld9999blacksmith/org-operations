using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common.Responses;

internal sealed record DocumentResponse(
    long Id,
    string DocType,
    string Name,
    DocumentStatus Status,
    string? FileName,
    IReadOnlyList<DocumentFieldResponse> Fields,
    IReadOnlyList<DocumentFlagResponse> Flags,
    bool OcrPending,
    DateOnly? SupplementDue,
    string? SupplementReason);

internal sealed record DocumentFieldResponse(
    long Id, string Key, string Label, string? OcrValue, decimal? Confidence, string? FinalValue, bool IsIdentity, ActorResponse? ConfirmedBy);

internal sealed record DocumentFlagResponse(DocumentFlagKind Kind, string Message, bool Resolved);

internal sealed record ReviewQueuePageResponse(IReadOnlyList<ReviewQueueItemResponse> Items, PageMeta Meta);

internal sealed record ReviewQueueItemResponse(long CaseId, string Name, DateOnly StartDate, int Pending, int Flags);

internal sealed record DocumentReviewResponse(long CaseId, ProcessPersonResponse Person, IReadOnlyList<DocumentResponse> Documents);

namespace HRM.Onboarding.Features.ListTrackMessages;

/// <summary>Messages of a case, newest first. A new hire only gets the common channel. Operation <c>listTrackMessages</c>.</summary>
internal sealed record ListTrackMessagesQuery(long CaseId, string? Channel, int Page, int PageSize) : IQuery<MessagePageResponse>;

namespace HRM.Offboarding.Features.ListOffboardingMessages;

/// <summary>Messages of a case; leavers and receivers never get the internal channel. Operation <c>listOffboardingMessages</c>.</summary>
internal sealed record ListOffboardingMessagesQuery(long CaseId, string? Channel, int Page, int PageSize) : IQuery<CaseMessagePageResponse>;

namespace HRM.Onboarding.Features.ListSessions;

/// <summary>Sessions that overlap a period of at most 92 days. Operation <c>listSessions</c>.</summary>
internal sealed record ListSessionsQuery(DateTimeOffset From, DateTimeOffset To) : IQuery<SessionListResponse>;

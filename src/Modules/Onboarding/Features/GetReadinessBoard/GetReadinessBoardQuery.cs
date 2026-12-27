namespace HRM.Onboarding.Features.GetReadinessBoard;

/// <summary>Who is ready for day 1, and what is overdue. A manager sees their team. Operation <c>getReadinessBoard</c>.</summary>
internal sealed record GetReadinessBoardQuery(string? TimeStatus) : IQuery<ReadinessBoardResponse>;

namespace HRM.Offboarding.Features.ListAccessRevocations;

/// <summary>Accounts to lock, with the planned time. Operation <c>listAccessRevocations</c>.</summary>
internal sealed record ListAccessRevocationsQuery(long LeaverId) : IQuery<AccessListResponse>;

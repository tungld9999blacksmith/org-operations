namespace HRM.Offboarding.Features.ListClearances;

/// <summary>Clearance of each department. Operation <c>listClearances</c>.</summary>
internal sealed record ListClearancesQuery(long LeaverId) : IQuery<ClearanceListResponse>;

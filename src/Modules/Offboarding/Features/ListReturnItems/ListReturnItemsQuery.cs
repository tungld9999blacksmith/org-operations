namespace HRM.Offboarding.Features.ListReturnItems;

/// <summary>Assets to take back. Operation <c>listReturnItems</c>.</summary>
internal sealed record ListReturnItemsQuery(long LeaverId) : IQuery<ReturnListResponse>;

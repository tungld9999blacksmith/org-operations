namespace HRM.Offboarding.Features.ListHandoverItems;

/// <summary>Handover items and sessions of a leaver. Operation <c>listHandoverItems</c>.</summary>
internal sealed record ListHandoverItemsQuery(long LeaverId) : IQuery<HandoverListResponse>;

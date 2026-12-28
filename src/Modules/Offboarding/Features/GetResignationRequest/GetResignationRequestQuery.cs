namespace HRM.Offboarding.Features.GetResignationRequest;

/// <summary>A request with the context the approvers need. Operation <c>getResignationRequest</c>.</summary>
internal sealed record GetResignationRequestQuery(long ResignationId) : IQuery<ResignationResponse>;

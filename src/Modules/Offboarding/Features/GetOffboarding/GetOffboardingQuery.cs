namespace HRM.Offboarding.Features.GetOffboarding;

/// <summary>A case with its leavers, steps, outcomes and preparation tasks. Operation <c>getOffboarding</c>.</summary>
internal sealed record GetOffboardingQuery(long CaseId) : IQuery<CaseDetailResponse>;

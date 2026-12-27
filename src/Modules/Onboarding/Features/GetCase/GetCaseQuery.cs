namespace HRM.Onboarding.Features.GetCase;

/// <summary>One case with its checklist. Operation <c>getCase</c>.</summary>
internal sealed record GetCaseQuery(long CaseId) : IQuery<CaseDetailResponse>;

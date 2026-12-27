namespace HRM.Onboarding.Features.CloseCase;

/// <summary>Closes a case when everything mandatory is done, and plans the probation review (BR-ONB-14). Operation <c>closeCase</c>.</summary>
internal sealed record CloseCaseCommand(long CaseId) : ICommand<CaseDetailResponse>;

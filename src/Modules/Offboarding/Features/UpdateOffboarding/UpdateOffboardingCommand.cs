namespace HRM.Offboarding.Features.UpdateOffboarding;

/// <summary>Changes the name or the notes of a case. Operation <c>updateOffboarding</c>.</summary>
internal sealed record UpdateOffboardingCommand(long CaseId, CaseUpdateBody Body) : ICommand<CaseDetailResponse>;

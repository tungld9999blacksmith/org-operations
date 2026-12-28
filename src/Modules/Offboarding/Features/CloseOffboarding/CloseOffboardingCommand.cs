namespace HRM.Offboarding.Features.CloseOffboarding;

/// <summary>Closes a case, or closes it with outstanding items and an owner (BR-OFB-15). Operation <c>closeOffboarding</c>.</summary>
internal sealed record CloseOffboardingCommand(long CaseId, CaseCloseBody Body) : ICommand<CaseDetailResponse>;

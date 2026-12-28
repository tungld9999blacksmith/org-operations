namespace HRM.Offboarding.Features.CreateOffboarding;

/// <summary>Creates a draft case; the recovery list comes from the asset ledger (BR-OFB-05). Operation <c>createOffboarding</c>.</summary>
internal sealed record CreateOffboardingCommand(CaseCreateBody Body) : ICommand<CaseDetailResponse>;

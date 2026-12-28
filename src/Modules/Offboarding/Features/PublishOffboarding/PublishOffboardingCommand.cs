namespace HRM.Offboarding.Features.PublishOffboarding;

/// <summary>Checks and publishes a case, then sends the tickets (BR-OFB-19). Operation <c>publishOffboarding</c>.</summary>
internal sealed record PublishOffboardingCommand(long CaseId) : ICommand<CaseDetailResponse>;

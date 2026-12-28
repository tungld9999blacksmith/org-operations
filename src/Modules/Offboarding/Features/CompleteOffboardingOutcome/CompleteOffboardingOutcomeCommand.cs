namespace HRM.Offboarding.Features.CompleteOffboardingOutcome;

/// <summary>Marks an outcome as done (BR-OFB-18). Operation <c>completeOffboardingOutcome</c>.</summary>
internal sealed record CompleteOffboardingOutcomeCommand(long OutcomeId, OutcomeCompleteBody Body) : ICommand<OffboardingOutcomeResponse>;

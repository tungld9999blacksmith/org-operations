namespace HRM.Offboarding.Features.CreateOffboardingOutcome;

/// <summary>Adds an expected outcome to a step. Operation <c>createOffboardingOutcome</c>.</summary>
internal sealed record CreateOffboardingOutcomeCommand(long CaseId, long StepId, OutcomeWriteBody Body) : ICommand<OffboardingOutcomeResponse>;

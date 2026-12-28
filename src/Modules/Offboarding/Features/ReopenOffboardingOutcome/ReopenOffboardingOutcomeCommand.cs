namespace HRM.Offboarding.Features.ReopenOffboardingOutcome;

/// <summary>Reopens an outcome with a reason. Operation <c>reopenOffboardingOutcome</c>.</summary>
internal sealed record ReopenOffboardingOutcomeCommand(long OutcomeId, ReasonBody Body) : ICommand<OffboardingOutcomeResponse>;

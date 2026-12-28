namespace HRM.Offboarding.Features.AssignOffboardingStep;

/// <summary>Gives a step to a department or a person (AC-UC-OFB-11). Operation <c>assignOffboardingStep</c>.</summary>
internal sealed record AssignOffboardingStepCommand(long CaseId, long StepId, StepOwnerBody Body) : ICommand<OffboardingStepResponse>;

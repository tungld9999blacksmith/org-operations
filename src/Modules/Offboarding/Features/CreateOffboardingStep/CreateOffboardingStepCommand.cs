namespace HRM.Offboarding.Features.CreateOffboardingStep;

/// <summary>Adds a step. Operation <c>createOffboardingStep</c>.</summary>
internal sealed record CreateOffboardingStepCommand(long CaseId, StepWriteBody Body) : ICommand<OffboardingStepResponse>;

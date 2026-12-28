namespace HRM.Offboarding.Features.UpdateOffboardingStep;

/// <summary>Changes a step. Operation <c>updateOffboardingStep</c>.</summary>
internal sealed record UpdateOffboardingStepCommand(long CaseId, long StepId, StepWriteBody Body) : ICommand<OffboardingStepResponse>;

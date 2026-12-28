namespace HRM.Offboarding.Features.DeleteOffboardingStep;

/// <summary>Removes a step from a draft case. Operation <c>deleteOffboardingStep</c>.</summary>
internal sealed record DeleteOffboardingStepCommand(long CaseId, long StepId) : IRequest<Result>;

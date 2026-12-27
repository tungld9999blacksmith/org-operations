namespace HRM.Onboarding.Features.AssignStep;

/// <summary>
/// Chooses who does a step. In a draft the choice is only recorded; in a running process the open ticket of the previous owner is
/// closed and the new owner gets one. Operation <c>assignStep</c>.
/// </summary>
internal sealed record AssignStepCommand(long ProcessId, long StepId, StepOwnerBody Owner) : ICommand<StepResponse>;

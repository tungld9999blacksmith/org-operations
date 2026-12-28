namespace HRM.Offboarding.Features.UpdateOffboardingPrepTask;

/// <summary>Assigns, completes or skips a preparation task. Operation <c>updateOffboardingPrepTask</c>.</summary>
internal sealed record UpdateOffboardingPrepTaskCommand(long PrepTaskId, PrepTaskUpdateBody Body) : ICommand<OffboardingPrepTaskResponse>;

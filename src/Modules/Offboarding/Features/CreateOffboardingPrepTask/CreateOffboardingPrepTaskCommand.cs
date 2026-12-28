namespace HRM.Offboarding.Features.CreateOffboardingPrepTask;

/// <summary>Adds a preparation task. Operation <c>createOffboardingPrepTask</c>.</summary>
internal sealed record CreateOffboardingPrepTaskCommand(long CaseId, PrepTaskWriteBody Body) : ICommand<OffboardingPrepTaskResponse>;

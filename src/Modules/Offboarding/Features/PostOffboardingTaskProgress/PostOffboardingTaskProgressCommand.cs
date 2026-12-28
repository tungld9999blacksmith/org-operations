namespace HRM.Offboarding.Features.PostOffboardingTaskProgress;

/// <summary>The owner of a task posts progress or completes it with a result. Operation <c>postOffboardingTaskProgress</c>.</summary>
internal sealed record PostOffboardingTaskProgressCommand(long CaseId, TaskProgressBody Body) : ICommand<TrackerTaskResponse>;

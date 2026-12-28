namespace HRM.Offboarding.Features.GetOffboardingTracker;

internal sealed class GetOffboardingTrackerHandler(CaseScope scope, TrackerBuilder tracker)
    : IRequestHandler<GetOffboardingTrackerQuery, Result<TrackerResponse>>
{
    private const int MaxPinned = 5;

    public async Task<Result<TrackerResponse>> Handle(GetOffboardingTrackerQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.CaseId, TrackerAccess.Roles, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<TrackerResponse>(loaded);
        }

        var (process, viewer) = loaded.Value;
        var items = (await tracker.BuildAsync(process, cancellationToken)).Where(i => TrackerPrivacy.CanSee(viewer, i)).ToList();
        var phases = TrackerBuilder.Phases.Select((name, index) =>
        {
            // Counted after the filter: a total would otherwise tell that hidden tasks exist.
            var tasks = items.Where(i => i.Phase == index).OrderBy(i => i.DueAt).Select(i => tracker.ToResponse(viewer, i)).ToList();
            var counted = tasks.Where(t => t.Status != TrackerStatus.Na).ToList();
            return new TrackerPhaseResponse(
                name, counted.Count(t => t.Status == TrackerStatus.Done), counted.Count,
                counted.Count(t => t.TimeStatus == TimeStatus.Overdue), tasks);
        }).ToList();
        var pinned = items.Where(i => i.CompletedAt is null && i.Status is not (TrackerStatus.Done or TrackerStatus.Na) && TrackerPrivacy.Owns(viewer, i))
            .OrderBy(i => i.DueAt).Take(MaxPinned).Select(i => i.Code).ToList();
        return Result.Success(new TrackerResponse(process.Id, process.LastWorkingDay, phases, pinned));
    }
}

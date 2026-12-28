namespace HRM.Offboarding.Features.PostOffboardingTaskProgress;

internal sealed class PostOffboardingTaskProgressHandler(
    CaseScope scope, TrackerBuilder tracker, IRecordRepository records, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<PostOffboardingTaskProgressCommand, Result<TrackerTaskResponse>>
{
    public async Task<Result<TrackerTaskResponse>> Handle(PostOffboardingTaskProgressCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.CaseId, TrackerAccess.Roles, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<TrackerTaskResponse>(loaded);
        }

        var (process, viewer) = loaded.Value;
        var body = request.Body;
        var item = (await tracker.BuildAsync(process, cancellationToken)).FirstOrDefault(i => i.Code == body.TaskCode);
        if (item is null || !TrackerPrivacy.CanSee(viewer, item))
        {
            return Fail.Invalid<TrackerTaskResponse>("Select a task of this case.", "taskCode");
        }

        if (!TrackerPrivacy.Owns(viewer, item))
        {
            return Fail.Denied<TrackerTaskResponse>("Only the owner of the task can post progress.");
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<TrackerTaskResponse>("The case is not running.");
        }

        if (item.Kind is not (TrackerKind.Step or TrackerKind.Prep))
        {
            return Fail.Conflict<TrackerTaskResponse>("This task closes by itself when its own form is completed.", item.Code);
        }

        if (item.Status is TrackerStatus.Done or TrackerStatus.Na)
        {
            return Fail.Conflict<TrackerTaskResponse>("This task is already done.", item.Code);
        }

        var now = clock.UtcNow;
        var complete = body.Complete == true;
        if (complete)
        {
            var completed = item.Kind == TrackerKind.Prep
                ? process.UpdatePrepTask(process.PrepTasks.First(t => TaskCodes.Prep(t.Id) == item.Code), new PrepTaskPatch(true, null, null, null, null),
                    user.UserId, now)
                : CompleteStep(process, process.ActiveSteps.First(s => TaskCodes.Step(s.Id) == item.Code), viewer, body.Result!, now);
            if (completed.IsFailure)
            {
                return Fail.Forward<TrackerTaskResponse>(completed);
            }
        }

        records.Add(new TaskProgressEntry(process.Id, item.Code, complete ? 100 : body.Percent!.Value, body.Result, body.Note, user.UserId, now));
        audit.Add(complete ? "TASK_COMPLETED" : "TASK_PROGRESS", "offboarding_case", process.Id, item.Code);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var updated = (await tracker.BuildAsync(process, cancellationToken)).First(i => i.Code == item.Code);
        return Result.Success(tracker.ToResponse(viewer, updated));
    }

    /// <summary>Completes the caller's outcomes of the step. A step with a ticket closes through the ticket.</summary>
    private Result CompleteStep(OffboardingProcess process, OffboardingStep step, CaseViewer viewer, string result, DateTimeOffset now)
    {
        if (step.HasOpenTicket)
        {
            return Fail.Conflict<TrackerTaskResponse>("Complete the ticket of this step instead.", TaskCodes.Step(step.Id));
        }

        var open = step.Outcomes.Where(o => !o.IsDone).ToList();
        if (open.Count == 0)
        {
            return Fail.Conflict<TrackerTaskResponse>("Add an outcome to this step first.", TaskCodes.Step(step.Id));
        }

        if (open.Any(o => o.AssigneeType == OutcomeAssigneeType.Leaver ? viewer.Self is null : !o.BelongsTo(viewer.UserId, viewer.Department)))
        {
            return Fail.Conflict<TrackerTaskResponse>("Other people still have open outcomes in this step.", TaskCodes.Step(step.Id));
        }

        foreach (var outcome in open)
        {
            var completed = process.CompleteOutcome(step, outcome, outcome.AssigneeType == OutcomeAssigneeType.Leaver ? viewer.Self : null, result, false,
                viewer.UserId, viewer.RoleName, now);
            if (completed.IsFailure)
            {
                return completed;
            }
        }

        return Result.Success();
    }
}

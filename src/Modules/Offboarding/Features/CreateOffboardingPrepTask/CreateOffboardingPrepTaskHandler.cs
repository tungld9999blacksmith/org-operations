namespace HRM.Offboarding.Features.CreateOffboardingPrepTask;

internal sealed class CreateOffboardingPrepTaskHandler(
    CaseScope scope, AssigneeRefs assignees, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock,
    OffboardingSchedule schedule)
    : IRequestHandler<CreateOffboardingPrepTaskCommand, Result<OffboardingPrepTaskResponse>>
{
    public async Task<Result<OffboardingPrepTaskResponse>> Handle(CreateOffboardingPrepTaskCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "add preparation tasks", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingPrepTaskResponse>(loaded);
        }

        var process = loaded.Value;
        var body = request.Body;
        if (body.StepId is { } stepId && process.FindStep(stepId) is null)
        {
            return Fail.Invalid<OffboardingPrepTaskResponse>("Select a step of this case.", "stepId");
        }

        var type = body.AssigneeType ?? PrepAssigneeType.Hr;
        long? assigneeId = null;
        if (type is PrepAssigneeType.Dept or PrepAssigneeType.User)
        {
            var resolved = await assignees.ResolveAsync(type == PrepAssigneeType.Dept, body.AssigneeRef, cancellationToken);
            if (resolved.IsFailure)
            {
                return Fail.Forward<OffboardingPrepTaskResponse>(resolved);
            }

            assigneeId = resolved.Value;
        }

        var added = process.AddPrepTask(new PrepTaskDraft(body.Text, type, assigneeId, body.LwdOffset ?? 0, body.StepId), schedule, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return Fail.Forward<OffboardingPrepTaskResponse>(added);
        }

        audit.Add("PREP_TASK_ADDED", "offboarding_case", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToPrepTask(added.Value));
    }
}

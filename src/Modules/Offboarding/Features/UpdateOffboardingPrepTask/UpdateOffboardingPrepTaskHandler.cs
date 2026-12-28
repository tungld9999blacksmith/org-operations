namespace HRM.Offboarding.Features.UpdateOffboardingPrepTask;

internal sealed class UpdateOffboardingPrepTaskHandler(
    IOffboardingRepository processes, CaseScope scope, AssigneeRefs assignees, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<UpdateOffboardingPrepTaskCommand, Result<OffboardingPrepTaskResponse>>
{
    private static readonly string[] Roles =
        [OffboardingRoles.OfbHr, OffboardingRoles.LineManager, OffboardingRoles.CbStaff, OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<OffboardingPrepTaskResponse>> Handle(UpdateOffboardingPrepTaskCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<OffboardingPrepTaskResponse>("Your role cannot change preparation tasks.");
        }

        if (await processes.FindByPrepTaskAsync(request.PrepTaskId, cancellationToken) is not { } process
            || process.FindPrepTask(request.PrepTaskId) is not { } task)
        {
            return Fail.NotFound<OffboardingPrepTaskResponse>("Preparation task", request.PrepTaskId);
        }

        var viewer = await scope.ViewerAsync(process, cancellationToken);
        var isAssignee = task.AssigneeType switch
        {
            PrepAssigneeType.Manager => viewer.TeamLeaverIds.Count > 0,
            PrepAssigneeType.User => task.AssigneeRef == user.UserId,
            PrepAssigneeType.Dept => viewer.Department is not null && viewer.Department == task.AssigneeRef,
            _ => false,
        };
        if (!viewer.IsHr && (!process.IsPublished || !isAssignee))
        {
            return Fail.NotFound<OffboardingPrepTaskResponse>("Preparation task", request.PrepTaskId);
        }

        var body = request.Body;
        if (!viewer.IsHr && (body.AssigneeRef is not null || body.Done == false))
        {
            return Fail.Denied<OffboardingPrepTaskResponse>("Only HR can reassign or reopen a preparation task.");
        }

        PrepAssigneeType? newType = null;
        long? newRef = null;
        if (body.AssigneeRef is not null)
        {
            // The contract sends only a reference: a department task stays with a department, everything else goes to a person.
            newType = task.AssigneeType == PrepAssigneeType.Dept ? PrepAssigneeType.Dept : PrepAssigneeType.User;
            var resolved = await assignees.ResolveAsync(newType == PrepAssigneeType.Dept, body.AssigneeRef, cancellationToken);
            if (resolved.IsFailure)
            {
                return Fail.Forward<OffboardingPrepTaskResponse>(resolved);
            }

            newRef = resolved.Value;
        }

        var updated = process.UpdatePrepTask(
            task, new PrepTaskPatch(body.Done, newType, newRef, body.NotApplicableReason, body.Note), user.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return Fail.Forward<OffboardingPrepTaskResponse>(updated);
        }

        audit.Add("PREP_TASK_UPDATED", "offboarding_prep_task", task.Id, onBehalf: viewer.IsHr && !isAssignee && task.AssigneeType != PrepAssigneeType.Hr);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToPrepTask(task));
    }
}

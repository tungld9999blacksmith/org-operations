namespace HRM.Offboarding.Features.CreateOffboardingOutcome;

internal sealed class CreateOffboardingOutcomeHandler(
    CaseScope scope, AssigneeRefs assignees, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<CreateOffboardingOutcomeCommand, Result<OffboardingOutcomeResponse>>
{
    public async Task<Result<OffboardingOutcomeResponse>> Handle(CreateOffboardingOutcomeCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "add outcomes", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingOutcomeResponse>(loaded);
        }

        var process = loaded.Value;
        if (process.FindStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<OffboardingOutcomeResponse>("Step", request.StepId);
        }

        var type = request.Body.AssigneeType;
        long? assigneeId = null;
        if (type != OutcomeAssigneeType.Leaver)
        {
            var resolved = await assignees.ResolveAsync(type == OutcomeAssigneeType.Dept, request.Body.AssigneeRef, cancellationToken);
            if (resolved.IsFailure)
            {
                return Fail.Forward<OffboardingOutcomeResponse>(resolved);
            }

            assigneeId = resolved.Value;
        }

        var added = process.AddOutcome(step, request.Body.Text, type, assigneeId, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return Fail.Forward<OffboardingOutcomeResponse>(added);
        }

        audit.Add("OUTCOME_ADDED", "offboarding_step", step.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToOutcome(step, added.Value));
    }
}

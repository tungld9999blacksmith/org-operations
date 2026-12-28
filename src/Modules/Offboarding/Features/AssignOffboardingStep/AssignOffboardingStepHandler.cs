namespace HRM.Offboarding.Features.AssignOffboardingStep;

internal sealed class AssignOffboardingStepHandler(
    CaseScope scope, StepOwnership ownership, IExecutionTickets tickets, StepTickets stepTickets, IAuditLog audit, ResponseBuilder responses,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<AssignOffboardingStepCommand, Result<OffboardingStepResponse>>
{
    public async Task<Result<OffboardingStepResponse>> Handle(AssignOffboardingStepCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "assign steps", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(loaded);
        }

        var process = loaded.Value;
        if (process.FindStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<OffboardingStepResponse>("Step", request.StepId);
        }

        if (await ownership.CheckAsync(process, step, request.Body, string.Empty, cancellationToken) is { } error)
        {
            return Result<OffboardingStepResponse>.Failure(error.Code, error);
        }

        var hadTicket = step.HasOpenTicket;
        var isPerson = request.Body.Mode == OwnerMode.Person;
        var assigned = process.AssignStep(
            step, isPerson ? request.Body.UserId : null, isPerson ? null : request.Body.DepartmentId, user.UserId, clock.UtcNow);
        if (assigned.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(assigned);
        }

        if (hadTicket)
        {
            // Saved first: only one ticket of a step may be open at a time, also inside one transaction.
            await tickets.CancelOpenAsync(StepTickets.StepModule, step.Id, "HR chose another owner.", cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (process.IsPublished)
        {
            await stepTickets.SendDefaultAsync(process, step, cancellationToken);
        }

        audit.Add("STEP_ASSIGNED", "offboarding_step", step.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.StepAsync(process, step, cancellationToken));
    }
}

namespace HRM.Offboarding.Features.UpdateOffboardingStep;

internal sealed class UpdateOffboardingStepHandler(
    CaseScope scope, IExecutionTickets tickets, StepTickets stepTickets, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<UpdateOffboardingStepCommand, Result<OffboardingStepResponse>>
{
    public async Task<Result<OffboardingStepResponse>> Handle(UpdateOffboardingStepCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "change steps", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(loaded);
        }

        var process = loaded.Value;
        if (process.FindStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<OffboardingStepResponse>("Step", request.StepId);
        }

        if (Versions.Problem(process, request.Body.Version) is { } stale)
        {
            return Result<OffboardingStepResponse>.Failure(stale.Code, stale);
        }

        var updated = process.UpdateStep(step, request.Body.ToDraft(), schedule, user.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(updated);
        }

        if (step.HasOpenTicket)
        {
            await tickets.RescheduleAsync(StepTickets.StepModule, step.Id, step.DueAt, stepTickets.When(process, step), cancellationToken);
        }

        audit.Add("STEP_UPDATED", "offboarding_step", step.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.StepAsync(process, step, cancellationToken));
    }
}

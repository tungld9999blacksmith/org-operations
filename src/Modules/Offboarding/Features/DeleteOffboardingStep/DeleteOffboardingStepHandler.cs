namespace HRM.Offboarding.Features.DeleteOffboardingStep;

internal sealed class DeleteOffboardingStepHandler(
    CaseScope scope, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<DeleteOffboardingStepCommand, Result>
{
    public async Task<Result> Handle(DeleteOffboardingStepCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "delete steps", cancellationToken);
        if (loaded.IsFailure)
        {
            return loaded;
        }

        var process = loaded.Value;
        if (process.FindStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<OffboardingStep>("Step", request.StepId);
        }

        var deleted = process.DeleteStep(step, user.UserId, clock.UtcNow);
        if (deleted.IsSuccess)
        {
            audit.Add("STEP_DELETED", "offboarding_step", step.Id);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return deleted;
    }
}

namespace HRM.Offboarding.Features.CreateOffboardingStep;

internal sealed class CreateOffboardingStepHandler(
    CaseScope scope, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CreateOffboardingStepCommand, Result<OffboardingStepResponse>>
{
    public async Task<Result<OffboardingStepResponse>> Handle(CreateOffboardingStepCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "add steps", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(loaded);
        }

        var process = loaded.Value;
        if (Versions.Problem(process, request.Body.Version) is { } stale)
        {
            return Result<OffboardingStepResponse>.Failure(stale.Code, stale);
        }

        var added = process.AddStep(request.Body.ToDraft(), schedule, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return Fail.Forward<OffboardingStepResponse>(added);
        }

        audit.Add("STEP_ADDED", "offboarding_case", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.StepAsync(process, added.Value, cancellationToken));
    }
}

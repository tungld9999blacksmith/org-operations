namespace HRM.Offboarding.Features.UpdateOffboarding;

internal sealed class UpdateOffboardingHandler(
    CaseScope scope, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<UpdateOffboardingCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(UpdateOffboardingCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "change a case", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(loaded);
        }

        var process = loaded.Value;
        if (Versions.Problem(process, request.Body.Version) is { } stale)
        {
            return Result<CaseDetailResponse>.Failure(stale.Code, stale);
        }

        var updated = process.Update(request.Body.Name, request.Body.Notes, user.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(updated);
        }

        audit.Add("OFFBOARDING_UPDATED", "offboarding_case", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.DetailAsync(process, cancellationToken));
    }
}

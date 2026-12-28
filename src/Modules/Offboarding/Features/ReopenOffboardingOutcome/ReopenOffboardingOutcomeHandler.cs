namespace HRM.Offboarding.Features.ReopenOffboardingOutcome;

internal sealed class ReopenOffboardingOutcomeHandler(
    IOffboardingRepository processes, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<ReopenOffboardingOutcomeCommand, Result<OffboardingOutcomeResponse>>
{
    public async Task<Result<OffboardingOutcomeResponse>> Handle(ReopenOffboardingOutcomeCommand request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.OfbHr))
        {
            return Fail.Denied<OffboardingOutcomeResponse>("Only HR can reopen an outcome.");
        }

        if (await processes.FindByOutcomeAsync(request.OutcomeId, cancellationToken) is not { } process
            || process.FindOutcome(request.OutcomeId) is not { } found)
        {
            return Fail.NotFound<OffboardingOutcomeResponse>("Outcome", request.OutcomeId);
        }

        var reopened = process.ReopenOutcome(found.Step, found.Outcome, user.UserId, clock.UtcNow);
        if (reopened.IsFailure)
        {
            return Fail.Forward<OffboardingOutcomeResponse>(reopened);
        }

        audit.Add("OUTCOME_REOPENED", "offboarding_outcome", found.Outcome.Id, request.Body.Reason.Trim());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToOutcome(found.Step, found.Outcome));
    }
}

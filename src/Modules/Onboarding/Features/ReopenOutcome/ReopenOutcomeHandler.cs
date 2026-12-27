using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.ReopenOutcome;

internal sealed class ReopenOutcomeHandler(
    IProcessRepository processes, ResponseBuilder responses, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<ReopenOutcomeCommand, Result<OutcomeResponse>>
{
    public async Task<Result<OutcomeResponse>> Handle(ReopenOutcomeCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<OutcomeResponse>("Only HR Onboarding can reopen outcomes.");
        }

        if (await processes.FindByOutcomeAsync(request.OutcomeId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<OutcomeResponse>("Outcome", request.OutcomeId);
        }

        var reopened = process.ReopenOutcome(request.OutcomeId, user.UserId, clock.UtcNow);
        if (reopened.IsFailure)
        {
            return OnboardingErrors.Forward<OutcomeResponse>(reopened);
        }

        audit.Add("OUTCOME_REOPENED", "outcome", request.OutcomeId, request.Reason.Trim());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<OutcomeResponse>.Success(await responses.OutcomeAsync(process, request.OutcomeId, cancellationToken));
    }
}

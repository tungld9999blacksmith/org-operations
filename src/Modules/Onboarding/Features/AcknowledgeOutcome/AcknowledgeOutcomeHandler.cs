using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.AcknowledgeOutcome;

internal sealed class AcknowledgeOutcomeHandler(
    CaseAccess access, ResponseBuilder responses, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<AcknowledgeOutcomeCommand, Result<OutcomeResponse>>
{
    public async Task<Result<OutcomeResponse>> Handle(AcknowledgeOutcomeCommand request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        if (own.IsFailure)
        {
            return OnboardingErrors.Forward<OutcomeResponse>(own);
        }

        var (process, _, person, _) = own.Value;
        var acknowledged = process.AcknowledgeOutcome(request.OutcomeId, person.Id, user.UserId, OnboardingRoles.NewHire, clock.UtcNow);
        if (acknowledged.IsFailure)
        {
            return OnboardingErrors.Forward<OutcomeResponse>(acknowledged);
        }

        audit.Add("OUTCOME_ACKNOWLEDGED", "outcome", request.OutcomeId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var response = await responses.OutcomeAsync(process, request.OutcomeId, cancellationToken);
        // A new hire does not see who else has confirmed.
        return Result<OutcomeResponse>.Success(response with
        {
            Acknowledgements = response.Acknowledgements.Where(a => a.PersonId == person.Id).ToList(),
        });
    }
}

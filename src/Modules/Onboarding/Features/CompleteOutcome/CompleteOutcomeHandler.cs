using HRM.Organization.Interfaces;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CompleteOutcome;

internal sealed class CompleteOutcomeHandler(
    IProcessRepository processes, IOrganizationDirectory directory, ResponseBuilder responses, IAuditLog audit, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<CompleteOutcomeCommand, Result<OutcomeResponse>>
{
    public async Task<Result<OutcomeResponse>> Handle(CompleteOutcomeCommand request, CancellationToken cancellationToken)
    {
        var role = OnboardingRoles.Main(user);
        if (role is null or OnboardingRoles.NewHire)
        {
            return Fail.Denied<OutcomeResponse>("Your role cannot complete outcomes.");
        }

        var process = await processes.FindByOutcomeAsync(request.OutcomeId, cancellationToken);
        if (process?.FindOutcome(request.OutcomeId) is not var (_, outcome))
        {
            return Fail.NotFound<OutcomeResponse>("Outcome", request.OutcomeId);
        }

        var isResponsible = await IsResponsibleAsync(outcome, cancellationToken);
        if (!isResponsible && !OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<OutcomeResponse>("This outcome belongs to someone else.");
        }

        var completed = process.CompleteOutcome(request.OutcomeId, request.Result, onBehalf: !isResponsible, user.UserId, role, clock.UtcNow);
        if (completed.IsFailure)
        {
            return OnboardingErrors.Forward<OutcomeResponse>(completed);
        }

        audit.Add("OUTCOME_COMPLETED", "outcome", request.OutcomeId, onBehalf: !isResponsible);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<OutcomeResponse>.Success(await responses.OutcomeAsync(process, request.OutcomeId, cancellationToken));
    }

    /// <summary>The person, a member of the department, or the lead of the person.</summary>
    private async Task<bool> IsResponsibleAsync(StepOutcome outcome, CancellationToken cancellationToken)
    {
        var me = await directory.FindEmployeeAsync(user.UserId, cancellationToken);
        if (outcome.BelongsTo(user.UserId, me?.DepartmentId))
        {
            return true;
        }

        return me is { IsLead: true, DepartmentId: not null } && outcome is { AssigneeType: OutcomeAssigneeType.User, AssigneeRef: { } assigneeId }
               && (await directory.FindEmployeeAsync(assigneeId, cancellationToken))?.DepartmentId == me.DepartmentId;
    }
}

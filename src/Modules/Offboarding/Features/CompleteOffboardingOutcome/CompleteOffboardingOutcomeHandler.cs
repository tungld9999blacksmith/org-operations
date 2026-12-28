namespace HRM.Offboarding.Features.CompleteOffboardingOutcome;

internal sealed class CompleteOffboardingOutcomeHandler(
    IOffboardingRepository processes, CaseScope scope, IOrganizationDirectory directory, IAuditLog audit, ResponseBuilder responses,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<CompleteOffboardingOutcomeCommand, Result<OffboardingOutcomeResponse>>
{
    private static readonly string[] Roles =
    [
        OffboardingRoles.OfbHr, OffboardingRoles.Leaver, OffboardingRoles.LineManager, OffboardingRoles.CbStaff, OffboardingRoles.SupportStaff,
        OffboardingRoles.SupportLead,
    ];

    public async Task<Result<OffboardingOutcomeResponse>> Handle(CompleteOffboardingOutcomeCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<OffboardingOutcomeResponse>("Your role cannot complete outcomes.");
        }

        if (await processes.FindByOutcomeAsync(request.OutcomeId, cancellationToken) is not { } process
            || process.FindOutcome(request.OutcomeId) is not { } found)
        {
            return Fail.NotFound<OffboardingOutcomeResponse>("Outcome", request.OutcomeId);
        }

        var viewer = await scope.ViewerAsync(process, cancellationToken);
        if (!viewer.IsHr && (!process.IsPublished || !viewer.Participates(process)))
        {
            return Fail.NotFound<OffboardingOutcomeResponse>("Outcome", request.OutcomeId);
        }

        var (step, outcome) = found;
        var isLeaverOutcome = outcome.AssigneeType == OutcomeAssigneeType.Leaver;
        var departmentId = viewer.Department
                           ?? (viewer.IsHr ? (await directory.FindEmployeeAsync(user.UserId, cancellationToken))?.DepartmentId : null);
        var isOwn = isLeaverOutcome ? viewer.Self is not null : outcome.BelongsTo(user.UserId, departmentId);
        if (!isOwn && !viewer.IsHr)
        {
            return Fail.Denied<OffboardingOutcomeResponse>("This outcome belongs to somebody else.");
        }

        // BR-OFB-18: work that HR does for somebody else is always recorded as such.
        var onBehalf = !isOwn;
        var completed = process.CompleteOutcome(
            step, outcome, isLeaverOutcome ? viewer.Self : null, request.Body.Result, onBehalf, user.UserId, viewer.RoleName, clock.UtcNow);
        if (completed.IsFailure)
        {
            return Fail.Forward<OffboardingOutcomeResponse>(completed);
        }

        audit.Add("OUTCOME_COMPLETED", "offboarding_outcome", outcome.Id, onBehalf: onBehalf);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToOutcome(step, outcome));
    }
}

using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.DecideResignationRequest;

internal sealed class DecideResignationRequestHandler(
    IResignationRepository resignations, IOrganizationDirectory directory, INotifier notifier, IAuditLog audit, ResignationView view,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<DecideResignationRequestCommand, Result<ResignationResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.LineManager, OffboardingRoles.Approver, OffboardingRoles.OfbHr];

    public async Task<Result<ResignationResponse>> Handle(DecideResignationRequestCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<ResignationResponse>("Your role cannot decide resignation requests.");
        }

        if (await resignations.FindAsync(request.ResignationId, cancellationToken) is not { } resignation)
        {
            return Fail.NotFound<ResignationResponse>("Resignation request", request.ResignationId);
        }

        if (resignation.EmployeeId == user.UserId || resignation.CreatedBy == user.UserId)
        {
            return Fail.Denied<ResignationResponse>("You cannot decide a request that you submitted or that is about you (BR-OFB-03).");
        }

        if (resignation.IsPending && !resignation.CanDecide(user.UserId, user.IsInRole))
        {
            return Fail.Denied<ResignationResponse>("This request waits for somebody else.");
        }

        var now = clock.UtcNow;
        var approve = request.Body.Decision == ApprovalDecision.Approve;
        var decided = resignation.Decide(approve, request.Body.ApprovedLwd, request.Body.Note, schedule.LocalDate(now), user.UserId, now);
        if (decided.IsFailure)
        {
            return Fail.Forward<ResignationResponse>(decided);
        }

        var name = (await directory.FindEmployeeAsync(resignation.EmployeeId, cancellationToken))?.FullName ?? $"Employee {resignation.EmployeeId}";
        var link = Links.Resignation(resignation.Id);
        switch (resignation.Status)
        {
            case ResignationStatus.Approved:
                var date = TimeParser.Format(resignation.ApprovedLwd!.Value);
                notifier.ToUser(resignation.EmployeeId, "RESIGNATION_APPROVED", $"Your request was approved. Last working day: {date}", link);
                notifier.ToRole(OffboardingRoles.OfbHr, "OFFBOARDING_CASE_REQUESTED", $"Create the offboarding case of {name}, last working day {date}", link);
                break;
            case ResignationStatus.Rejected:
                notifier.ToUser(resignation.EmployeeId, "RESIGNATION_REJECTED", "Your resignation request was rejected", link);
                break;
            default:
                ResignationNotices.NextStep(notifier, resignation, name);
                break;
        }

        audit.Add(approve ? "RESIGNATION_STEP_APPROVED" : "RESIGNATION_REJECTED", "resignation", resignation.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await view.ToResponseAsync(resignation, withContext: true, cancellationToken));
    }
}

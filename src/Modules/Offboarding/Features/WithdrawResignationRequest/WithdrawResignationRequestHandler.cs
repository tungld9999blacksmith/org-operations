using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.WithdrawResignationRequest;

internal sealed class WithdrawResignationRequestHandler(
    IResignationRepository resignations, IOffboardingRepository processes, IExecutionTickets tickets, IOrganizationDirectory directory,
    INotifier notifier, IAuditLog audit, ResignationView view, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<WithdrawResignationRequestCommand, Result<ResignationResponse>>
{
    public async Task<Result<ResignationResponse>> Handle(WithdrawResignationRequestCommand request, CancellationToken cancellationToken)
    {
        var isHr = user.IsInRole(OffboardingRoles.OfbHr);
        if (!isHr && !user.IsInRole(OffboardingRoles.Leaver))
        {
            return Fail.Denied<ResignationResponse>("Your role cannot withdraw a resignation request.");
        }

        var resignation = await resignations.FindAsync(request.ResignationId, cancellationToken);
        if (resignation is null || (!isHr && resignation.EmployeeId != user.UserId))
        {
            return Fail.NotFound<ResignationResponse>("Resignation request", request.ResignationId);
        }

        var now = clock.UtcNow;
        var process = await processes.FindByResignationAsync(resignation.Id, cancellationToken);
        var withdrawn = resignation.Withdraw(request.Body.Reason, process?.LastWorkingDay, schedule.LocalDate(now));
        if (withdrawn.IsFailure)
        {
            return Fail.Forward<ResignationResponse>(withdrawn);
        }

        var name = (await directory.FindEmployeeAsync(resignation.EmployeeId, cancellationToken))?.FullName ?? $"Employee {resignation.EmployeeId}";
        if (process?.CurrentLeavers.FirstOrDefault(l => l.ResignationId == resignation.Id) is { } leaver)
        {
            // BR-OFB-04: the case stops, recovery tickets close and no account is locked.
            var removed = process.RemoveLeaver(leaver, user.UserId, now);
            if (removed.IsFailure)
            {
                return Fail.Forward<ResignationResponse>(removed);
            }

            const string Reason = "The resignation was withdrawn. The employee stays and keeps all access.";
            if (process.Status == OffboardingStatus.Cancelled)
            {
                foreach (var step in process.Steps)
                {
                    await tickets.CancelOpenAsync(StepTickets.StepModule, step.Id, Reason, cancellationToken);
                }
            }
            else
            {
                await tickets.RemovePersonAsync(StepTickets.Modules, process.Id, leaver.Id, Reason, cancellationToken);
            }

            audit.Add("LEAVER_REMOVED", "offboarding_case", process.Id, $"leaver:{leaver.Id}");
        }

        notifier.ToRole(OffboardingRoles.OfbHr, "RESIGNATION_WITHDRAWN",
            $"The resignation of {name} was withdrawn{(isHr ? string.Empty : ". Check that the company agreed")}", Links.Resignation(resignation.Id));
        if (resignation.ManagerId is { } managerId)
        {
            notifier.ToUser(managerId, "RESIGNATION_WITHDRAWN", $"The resignation of {name} was withdrawn", Links.Resignation(resignation.Id));
        }

        audit.Add("RESIGNATION_WITHDRAWN", "resignation", resignation.Id, "company agreement confirmed by the caller", onBehalf: resignation.EmployeeId != user.UserId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await view.ToResponseAsync(resignation, withContext: false, cancellationToken));
    }
}

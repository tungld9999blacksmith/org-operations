using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.CloseOffboarding;

internal sealed class CloseOffboardingHandler(
    CaseScope scope, IRecordRepository records, IExecutionTickets tickets, IOrganizationDirectory directory, IEmploymentRecords employments,
    INotifier notifier, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CloseOffboardingCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(CloseOffboardingCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "close a case", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(loaded);
        }

        var process = loaded.Value;
        var body = request.Body;
        if (body.OutstandingOwnerId is { } ownerId
            && (await directory.FindEmployeeAsync(ownerId, cancellationToken) is not { IsActive: true }
                || process.CurrentLeavers.Any(l => l.EmployeeId == ownerId)))
        {
            return Fail.Invalid<CaseDetailResponse>("Select a person who keeps working here.", "outstandingOwnerId");
        }

        var ids = process.CurrentLeavers.Select(l => l.Id).ToList();
        var missing = CloseChecklist.Missing(
            process,
            await records.ListAsync<ReturnItem>(ids, cancellationToken),
            await records.ListAsync<AccessRevocation>(ids, cancellationToken),
            await records.ListAsync<Clearance>(ids, cancellationToken),
            await records.ListAsync<SettlementInput>(ids, cancellationToken),
            await records.ListAsync<OffboardingDocument>(ids, cancellationToken),
            await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken));

        var now = clock.UtcNow;
        var closed = process.Close(missing, body.WithOutstanding == true, body.OutstandingOwnerId, body.Note, schedule.LocalDate(now), user.UserId, now);
        if (closed.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(closed);
        }

        await employments.MarkLeftAsync(process.CurrentLeavers.Select(l => l.EmployeeId).ToList(), cancellationToken);
        if (process.OutstandingOwnerId is { } followUpId)
        {
            notifier.ToUser(followUpId, "OUTSTANDING_ITEMS", $"{process.Name} was closed with {missing.Count} outstanding items. Follow them up",
                Links.Case(process.Id));
        }

        audit.Add(process.Status == OffboardingStatus.Closed ? "OFFBOARDING_CLOSED" : "OFFBOARDING_CLOSED_WITH_OUTSTANDING", "offboarding_case",
            process.Id, missing.Count == 0 ? null : $"{missing.Count} outstanding");
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.DetailAsync(process, cancellationToken));
    }
}

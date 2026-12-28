namespace HRM.Offboarding.Features.GetMyOffboarding;

internal sealed class GetMyOffboardingHandler(
    IOffboardingRepository processes, IRecordRepository records, ResponseBuilder responses, ReturnViews returnViews, ICurrentUser user, IClock clock,
    OffboardingSchedule schedule)
    : IRequestHandler<GetMyOffboardingQuery, Result<LeaverHomeResponse>>
{
    public async Task<Result<LeaverHomeResponse>> Handle(GetMyOffboardingQuery request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.Leaver))
        {
            return Fail.Denied<LeaverHomeResponse>("This page is for employees who are leaving.");
        }

        var process = await processes.FindPublishedByEmployeeAsync(user.UserId, cancellationToken);
        if (process?.CurrentLeavers.FirstOrDefault(l => l.EmployeeId == user.UserId) is not { } leaver)
        {
            return Fail.Of<LeaverHomeResponse>(ErrorCodes.ResourceNotFound, "You have no offboarding case.", null);
        }

        var now = clock.UtcNow;
        long[] ids = [leaver.Id];
        var handover = await records.ListAsync<HandoverItem>(ids, cancellationToken);
        var returns = await records.ListAsync<ReturnItem>(ids, cancellationToken);
        var documents = await records.ListAsync<OffboardingDocument>(ids, cancellationToken);
        var settlement = (await records.ListAsync<SettlementInput>(ids, cancellationToken)).FirstOrDefault();

        // BR-OFB-12: amounts are shown only after the settlement is locked.
        var clearances = settlement is null ? [] : await records.ListAsync<Clearance>(ids, cancellationToken);
        var mapper = await responses.RecordsAsync(
            handover.Select(i => (long?)i.ReceiverId).Concat(clearances.Select(c => c.RespondedBy)), cancellationToken);
        return Result.Success(new LeaverHomeResponse(
            process.LastWorkingDay,
            Math.Max(0, OffboardingSchedule.WorkingDaysBetween(schedule.LocalDate(now), process.LastWorkingDay)),
            process.ActiveSteps.SelectMany(s => s.Outcomes.OrderBy(o => o.SortOrder).Where(o => o.AssigneeType == OutcomeAssigneeType.Leaver)
                .Select(o => ToTodo(s, o, leaver, now))).ToList(),
            handover.OrderBy(i => i.DueAt).Select(mapper.ToResponse).ToList(),
            await returnViews.ToResponsesAsync(process, returns, cancellationToken),
            clearances.Select(mapper.ToResponse).ToList(),
            documents.Where(d => d.Status != OffboardingDocStatus.Draft).Select(RecordMapper.ToResponse).ToList(),
            settlement is null ? null : RecordMapper.ToResponse(settlement)));
    }

    private LeaverTodoResponse ToTodo(OffboardingStep step, OffboardingOutcome outcome, Leaver leaver, DateTimeOffset now)
    {
        // In a batch the outcome closes when every leaver did it; this leaver may be done earlier.
        var done = outcome.IsDone || outcome.DoneByLeaverIds.Contains(leaver.Id);
        var status = done && !outcome.IsDone ? TimeStatus.OnTrack : schedule.StatusOf(step.DueAt, outcome.CompletedAt, now);
        return new LeaverTodoResponse(outcome.Id, outcome.Text, done, step.DueAt, status, outcome.CompletedAt);
    }
}

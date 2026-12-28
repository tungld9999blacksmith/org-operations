namespace HRM.Offboarding.Features.ChangeLastWorkingDay;

internal sealed class ChangeLastWorkingDayHandler(
    CaseScope scope, IExecutionTickets tickets, StepTickets stepTickets, RecordRescheduler rescheduler, NameBookFactory names, CaseNotices notices,
    IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<ChangeLastWorkingDayCommand, Result<LwdChangeResponse>>
{
    public async Task<Result<LwdChangeResponse>> Handle(ChangeLastWorkingDayCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "change the last working day", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<LwdChangeResponse>(loaded);
        }

        var process = loaded.Value;
        if (Versions.Problem(process, request.Body.Version) is { } stale)
        {
            return Result<LwdChangeResponse>.Failure(stale.Code, stale);
        }

        var now = clock.UtcNow;
        var changed = process.ChangeLastWorkingDay(
            request.Body.LastWorkingDay, request.Body.AgreedEarlier == true, schedule.LocalDate(now), schedule, user.UserId, now, out var moved);
        if (changed.IsFailure)
        {
            return Fail.Forward<LwdChangeResponse>(changed);
        }

        var busy = new List<LwdBusyAssigneeResponse>();
        if (moved)
        {
            await rescheduler.MoveAsync(process, cancellationToken);
            var book = await names.ForAsync(process, cancellationToken);
            foreach (var step in process.ActiveSteps.Where(s => s.CompletedAt is null))
            {
                if (step.HasOpenTicket)
                {
                    await tickets.RescheduleAsync(StepTickets.StepModule, step.Id, step.DueAt, stepTickets.When(process, step), cancellationToken);
                }

                if (step.OwnerUserId is { } ownerId && await stepTickets.IsBusyAsync(process, step, ownerId, cancellationToken))
                {
                    busy.Add(new LwdBusyAssigneeResponse(step.Id, book.Person(ownerId) ?? $"User {ownerId}"));
                }
            }

            if (process.IsPublished)
            {
                var title = $"{process.Name}: the last working day is now {TimeParser.Format(process.LastWorkingDay)}";
                notices.ToLeavers(process, "LWD_CHANGED", title);
                notices.ToManagers(process, "LWD_CHANGED", title);
                await notices.ToDepartmentAsync(DepartmentCodes.InformationTechnology, "LWD_CHANGED", $"{title}. Lock the accounts at the new time",
                    Links.Case(process.Id), cancellationToken);
            }

            audit.Add("LWD_CHANGED", "offboarding_case", process.Id, process.LastWorkingDay.ToString("O"));
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(new LwdChangeResponse(await responses.DetailAsync(process, cancellationToken), busy));
    }
}

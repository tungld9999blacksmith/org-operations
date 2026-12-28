namespace HRM.Offboarding.Features.PublishOffboarding;

internal sealed class PublishOffboardingHandler(
    CaseScope scope, IRecordRepository records, Departments departments, StepTickets stepTickets, CaseNotices notices, IAuditLog audit,
    ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<PublishOffboardingCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(PublishOffboardingCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "publish a case", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(loaded);
        }

        var process = loaded.Value;
        var now = clock.UtcNow;
        var published = process.Publish(user.UserId, now);
        if (published.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(published);
        }

        // Nothing is saved on the failure paths, so the changed aggregate is dropped with the request.
        var clearanceDepartments = new List<DepartmentInfo>();
        foreach (var code in departments.ClearanceCodes)
        {
            if (await departments.FindAsync(code, cancellationToken) is not { } department)
            {
                return Result<CaseDetailResponse>.Failure(ErrorCodes.PublishValidationFailed, Departments.Missing(code));
            }

            clearanceDepartments.Add(department);
        }

        var clearanceDue = schedule.ClearanceDue(process.LastWorkingDay);
        foreach (var leaver in process.CurrentLeavers)
        {
            foreach (var department in clearanceDepartments)
            {
                // A short notice must not start with a deadline that has already passed.
                records.Add(new Clearance(leaver, department.Id, clearanceDue > now ? clearanceDue : schedule.At(WorkingDays.Add(schedule.LocalDate(now), 1))));
            }
        }

        if (process.LocksAtOnce)
        {
            foreach (var access in await records.ListAsync<AccessRevocation>(process.CurrentLeavers.Select(l => l.Id).ToList(), cancellationToken))
            {
                access.Reschedule(now);
            }

            await notices.ToDepartmentAsync(DepartmentCodes.InformationTechnology, "LOCK_NOW", $"{process.Name}: lock every account now",
                Links.Case(process.Id), cancellationToken);
        }

        foreach (var step in process.ActiveSteps.Where(s => s is { HasOwner: true, CompletedAt: null }).ToList())
        {
            await stepTickets.SendDefaultAsync(process, step, cancellationToken);
        }

        foreach (var department in clearanceDepartments)
        {
            await notices.ToDepartmentAsync(department.Id, "CLEARANCE_REQUESTED", $"{process.Name}: answer the clearance", Links.Case(process.Id),
                cancellationToken);
        }

        var date = TimeParser.Format(process.LastWorkingDay);
        notices.ToLeavers(process, "OFFBOARDING_STARTED", $"Your offboarding plan is ready. Last working day: {date}");
        notices.ToManagers(process, "OFFBOARDING_STARTED", $"{process.Name} started. Choose who takes over the work before {date}");
        audit.Add("OFFBOARDING_PUBLISHED", "offboarding_case", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.DetailAsync(process, cancellationToken));
    }
}

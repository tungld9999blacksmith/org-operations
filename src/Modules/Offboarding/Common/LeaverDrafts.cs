namespace HRM.Offboarding.Common;

/// <summary>Builds and checks the leavers of a create or add request.</summary>
internal sealed class LeaverDrafts(
    IOffboardingRepository processes, IOrganizationDirectory directory, IEmploymentRecords employments, IClock clock, OffboardingSchedule schedule)
{
    public async Task<Result<IReadOnlyList<LeaverDraft>>> FromBodiesAsync(
        IReadOnlyList<LeaverWriteBody> bodies, CancellationToken cancellationToken)
    {
        var today = schedule.LocalDate(clock.UtcNow);
        var ids = bodies.Select(b => b.EmployeeId).ToList();
        var people = await directory.GetEmployeesAsync(ids.Concat(bodies.Select(b => b.ManagerId).OfType<long>()), cancellationToken);
        var employment = await employments.GetAsync(ids, cancellationToken);
        var errors = new List<Error>();
        var drafts = new List<LeaverDraft>();
        for (var i = 0; i < bodies.Count; i++)
        {
            var body = bodies[i];
            if (people.GetValueOrDefault(body.EmployeeId) is not { IsActive: true } employee)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "Select an employee who works here.", $"leavers[{i}].employeeId"));
                continue;
            }

            if (body.ManagerId is { } managerId && ManagerProblem(body.EmployeeId, managerId, people.GetValueOrDefault(managerId)) is { } problem)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, problem, $"leavers[{i}].managerId"));
                continue;
            }

            if (body.SubmittedAt > today)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "The submission date cannot be in the future.", $"leavers[{i}].submittedAt"));
                continue;
            }

            drafts.Add(new LeaverDraft(employee, body.ContractType, body.ManagerId ?? employment.GetValueOrDefault(body.EmployeeId)?.ManagerId,
                body.SubmittedAt ?? today, body.Source ?? LeaverSource.Manual));
        }

        return errors.Count > 0
            ? Result<IReadOnlyList<LeaverDraft>>.Failure(ErrorCodes.ValidationFailed, errors.ToArray())
            : Result.Success<IReadOnlyList<LeaverDraft>>(drafts);
    }

    public static string? ManagerProblem(long employeeId, long managerId, EmployeeInfo? manager) =>
        managerId == employeeId ? "Select somebody else: nobody is their own line manager."
        : manager is not { IsActive: true } ? "Select a manager who works here."
        : null;

    /// <summary>AC-UC-OFB-02: one open case for each employee.</summary>
    public async Task<Error?> FindOpenCaseAsync(IReadOnlyList<LeaverDraft> drafts, CancellationToken cancellationToken)
    {
        var open = await processes.FindOpenCasesAsync(drafts.Select(d => d.Employee.UserId).ToList(), cancellationToken);
        var first = drafts.FirstOrDefault(d => open.ContainsKey(d.Employee.UserId));
        return first is null
            ? null
            : new Error(ErrorCodes.CaseAlreadyOpen, $"{first.Employee.FullName} already has an open case: {open[first.Employee.UserId]}.",
                $"employee:{first.Employee.UserId}");
    }
}

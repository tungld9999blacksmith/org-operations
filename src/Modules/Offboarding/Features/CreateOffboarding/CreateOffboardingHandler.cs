using System.Globalization;

namespace HRM.Offboarding.Features.CreateOffboarding;

internal sealed class CreateOffboardingHandler(
    IOffboardingRepository processes, IResignationRepository resignations, IOrganizationDirectory directory, LeaverDrafts leaverDrafts,
    Departments departments, RecoveryPlanner recovery, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user,
    IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CreateOffboardingCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(CreateOffboardingCommand request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.OfbHr))
        {
            return Fail.Denied<CaseDetailResponse>("Only HR can create an offboarding case.");
        }

        var body = request.Body;
        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        if (body.LastWorkingDay < today)
        {
            return Fail.Invalid<CaseDetailResponse>("Select today or a later date.", "lastWorkingDay");
        }

        var typed = await leaverDrafts.FromBodiesAsync(body.Leavers ?? [], cancellationToken);
        if (typed.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(typed);
        }

        var approved = await FromResignationsAsync(body.ResignationIds ?? [], body.LastWorkingDay, cancellationToken);
        if (approved.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(approved);
        }

        List<LeaverDraft> drafts = [.. approved.Value, .. typed.Value];
        if (await leaverDrafts.FindOpenCaseAsync(drafts, cancellationToken) is { } open)
        {
            return Result<CaseDetailResponse>.Failure(open.Code, open);
        }

        var templates = await processes.ListTemplatesAsync(cancellationToken);
        var template = body.TemplateId is { } templateId
            ? templates.FirstOrDefault(t => t.Id == templateId)
            : templates.FirstOrDefault(t => t.IsDefaultFor(body.ReasonCode));
        if (template is null)
        {
            return Fail.Invalid<CaseDetailResponse>("Select an existing template.", "templateId");
        }

        var name = !string.IsNullOrWhiteSpace(body.Name) ? body.Name
            : drafts.Count == 1 ? $"Offboarding {drafts[0].Employee.FullName}"
            : $"Offboarding {TimeParser.Format(body.LastWorkingDay)}";
        var process = OffboardingProcess.Create(
            await NextCodeAsync(today, cancellationToken), name, body.Type, body.ReasonCode, body.LastWorkingDay, template.Id, schedule, user.UserId, now);
        if (drafts.Count > 0)
        {
            var added = process.AddLeavers(drafts, user.UserId, now);
            if (added.IsFailure)
            {
                return Fail.Forward<CaseDetailResponse>(added);
            }
        }

        var byCode = (await departments.AllAsync(cancellationToken)).ToDictionary(d => d.Code, d => d.Id);
        foreach (var step in template.Steps.OrderBy(s => s.SortOrder))
        {
            process.AddStep(step.ToDraft(code => byCode.TryGetValue(code, out var id) ? id : null), schedule, user.UserId, now);
        }

        processes.Add(process);
        if (await recovery.AddAsync(process, process.Leavers.ToList(), cancellationToken) is { } missing)
        {
            return Result<CaseDetailResponse>.Failure(missing.Code, missing);
        }

        audit.Add("OFFBOARDING_CREATED", "offboarding_case", null, process.Code);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.DetailAsync(process, cancellationToken));
    }

    private async Task<Result<IReadOnlyList<LeaverDraft>>> FromResignationsAsync(
        IReadOnlyList<long> ids, DateOnly lastWorkingDay, CancellationToken cancellationToken)
    {
        var drafts = new List<LeaverDraft>();
        if (ids.Count == 0)
        {
            return Result.Success<IReadOnlyList<LeaverDraft>>(drafts);
        }

        var found = await resignations.ListAsync(ids, cancellationToken);
        var people = await directory.GetEmployeesAsync(found.Select(r => r.EmployeeId), cancellationToken);
        foreach (var id in ids.Distinct())
        {
            if (found.FirstOrDefault(r => r.Id == id) is not { Status: ResignationStatus.Approved } resignation
                || people.GetValueOrDefault(resignation.EmployeeId) is not { IsActive: true } employee)
            {
                return Fail.Invalid<IReadOnlyList<LeaverDraft>>($"Request {id} is not approved. Select approved requests only.", "resignationIds");
            }

            if (resignation.ApprovedLwd != lastWorkingDay)
            {
                return Fail.Invalid<IReadOnlyList<LeaverDraft>>(
                    $"Request {id} was approved for {TimeParser.Format(resignation.ApprovedLwd!.Value)}. Use that last working day.", "lastWorkingDay");
            }

            drafts.Add(new LeaverDraft(employee, resignation.ContractType, resignation.ManagerId, resignation.SubmittedOn, LeaverSource.ApprovedRequest,
                resignation.Id, resignation.AgreedEarlier, resignation.AgreementFileId));
        }

        return Result.Success<IReadOnlyList<LeaverDraft>>(drafts);
    }

    /// <summary><c>OFB-yyyy-nnn</c>. The unique index stops two requests that take the same number at the same moment.</summary>
    private async Task<string> NextCodeAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"OFB-{today.Year}-");
        return prefix + (await processes.CountByCodePrefixAsync(prefix, cancellationToken) + 1).ToString("000", CultureInfo.InvariantCulture);
    }
}

using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.CreateResignationRequest;

internal sealed class CreateResignationRequestHandler(
    IResignationRepository resignations, IOffboardingRepository processes, IRecordRepository records, IOrganizationDirectory directory,
    IEmploymentRecords employments, INotifier notifier, IAuditLog audit, ResignationView view, IUnitOfWork unitOfWork, ICurrentUser user,
    IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CreateResignationRequestCommand, Result<ResignationResponse>>
{
    /// <summary>The other reasons are decisions of the company, so only HR can use them.</summary>
    private static readonly ResignationReason[] EmployeeReasons =
    [
        ResignationReason.Resignation, ResignationReason.ContractEnd, ResignationReason.MutualAgreement, ResignationReason.Retirement,
    ];

    public async Task<Result<ResignationResponse>> Handle(CreateResignationRequestCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var isHr = user.IsInRole(OffboardingRoles.OfbHr);
        if (!isHr && !user.IsInRole(OffboardingRoles.Leaver))
        {
            return Fail.Denied<ResignationResponse>("Your role cannot submit a resignation request.");
        }

        var onBehalf = body.EmployeeId is not null && body.EmployeeId != user.UserId;
        if (!isHr && onBehalf)
        {
            return Fail.Denied<ResignationResponse>("You can submit a request for yourself only.");
        }

        if (isHr && !user.IsInRole(OffboardingRoles.Leaver) && body.EmployeeId is null)
        {
            return Fail.Invalid<ResignationResponse>("Select the employee.", "employeeId");
        }

        if (onBehalf && string.IsNullOrWhiteSpace(body.Note))
        {
            return Fail.Invalid<ResignationResponse>("Enter the basis for submitting on behalf, for example the signed letter.", "note");
        }

        if (!isHr && !EmployeeReasons.Contains(body.ReasonCode))
        {
            return Fail.Invalid<ResignationResponse>("Only HR can use this reason. Select another reason.", "reasonCode");
        }

        var employeeId = body.EmployeeId ?? user.UserId;
        if (await directory.FindEmployeeAsync(employeeId, cancellationToken) is not { IsActive: true } employee)
        {
            return Fail.Invalid<ResignationResponse>("Select an employee who works here.", "employeeId");
        }

        if (await employments.FindAsync(employeeId, cancellationToken) is not { } employment)
        {
            return Fail.Invalid<ResignationResponse>("The employment record is missing. Ask HR to complete it.", "employeeId");
        }

        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        if (body.DesiredLwd < today)
        {
            return Fail.Invalid<ResignationResponse>("Select today or a later date.", "desiredLwd");
        }

        if (body.AgreementFileId is { } fileId && !await records.AllFilesExistAsync([fileId], cancellationToken))
        {
            return Fail.Invalid<ResignationResponse>("The agreement file does not exist.", "agreementFileId");
        }

        if (await resignations.HasOpenAsync(employeeId, cancellationToken))
        {
            return Fail.Conflict<ResignationResponse>("There is already an open resignation request.");
        }

        if ((await processes.FindOpenCasesAsync([employeeId], cancellationToken)).TryGetValue(employeeId, out var code))
        {
            return Fail.Of<ResignationResponse>(ErrorCodes.CaseAlreadyOpen, $"There is already an open offboarding case: {code}.", null);
        }

        var leadId = (await directory.ListDepartmentsAsync(cancellationToken)).FirstOrDefault(d => d.Id == employee.DepartmentId)?
            .LeadUserIds.FirstOrDefault(id => id != employeeId);
        var resignation = new ResignationRequest(
            new ResignationDraft(employeeId, body.ReasonCode, employment.ContractType, employment.ManagerId, leadId == 0 ? null : leadId, today,
                body.DesiredLwd, body.AgreedEarlier == true, body.AgreementFileId, body.Note), user.UserId, now);
        if (!resignation.AgreedEarlier && resignation.DesiredLwd < resignation.EarliestLwd)
        {
            return Result<ResignationResponse>.Failure(ErrorCodes.NoticePeriodNotMet,
                NoticePeriod.Violation("desiredLwd", null, resignation.EarliestLwd));
        }

        resignations.Add(resignation);
        audit.Add("RESIGNATION_SUBMITTED", "resignation", null, $"employee:{employeeId}", onBehalf);
        ResignationNotices.NextStep(notifier, resignation, employee.FullName);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await view.ToResponseAsync(resignation, withContext: false, cancellationToken));
    }
}

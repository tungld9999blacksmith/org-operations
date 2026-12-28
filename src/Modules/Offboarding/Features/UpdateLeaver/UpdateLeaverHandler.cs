namespace HRM.Offboarding.Features.UpdateLeaver;

internal sealed class UpdateLeaverHandler(
    CaseScope scope, IRecordRepository records, IOrganizationDirectory directory, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<UpdateLeaverCommand, Result<LeaverResponse>>
{
    public async Task<Result<LeaverResponse>> Handle(UpdateLeaverCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "change a leaver", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<LeaverResponse>(loaded);
        }

        var process = loaded.Value;
        if (process.FindLeaver(request.LeaverId) is not { } leaver)
        {
            return Fail.NotFound<LeaverResponse>("Leaver", request.LeaverId);
        }

        var body = request.Body;
        if (body.ManagerId is { } managerId
            && LeaverDrafts.ManagerProblem(leaver.EmployeeId, managerId, await directory.FindEmployeeAsync(managerId, cancellationToken)) is { } problem)
        {
            return Fail.Invalid<LeaverResponse>(problem, "managerId");
        }

        if (body.AgreementFileId is { } fileId && !await records.AllFilesExistAsync([fileId], cancellationToken))
        {
            return Fail.Invalid<LeaverResponse>("The agreement file does not exist.", "agreementFileId");
        }

        var updated = process.UpdateLeaver(
            leaver, body.ContractType, body.ManagerId, body.AgreedEarlier, body.AgreementFileId, user.UserId, clock.UtcNow);
        if (updated.IsFailure)
        {
            return Fail.Forward<LeaverResponse>(updated);
        }

        audit.Add("LEAVER_UPDATED", "offboarding_leaver", leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.MapperAsync(process, cancellationToken)).ToLeaver(leaver));
    }
}

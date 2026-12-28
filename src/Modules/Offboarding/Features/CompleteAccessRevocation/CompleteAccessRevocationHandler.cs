using HRM.Assets.Interfaces;

namespace HRM.Offboarding.Features.CompleteAccessRevocation;

internal sealed class CompleteAccessRevocationHandler(
    CaseScope scope, IRecordRepository records, IAssetLedger ledger, Departments departments, IAuditLog audit, ResponseBuilder responses,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CompleteAccessRevocationCommand, Result<AccessRevocationResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<AccessRevocationResponse>> Handle(CompleteAccessRevocationCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<AccessRevocationResponse>("Only IT can confirm that an account is locked.");
        }

        var access = await records.FindAsync<AccessRevocation>(request.RevocationId, cancellationToken);
        var loaded = access is null
            ? null
            : await scope.LoadLeaverAsync(access.LeaverId, Roles, (v, _) => v.Department is not null, cancellationToken);
        if (access is null || loaded!.IsFailure)
        {
            return Fail.NotFound<AccessRevocationResponse>("Account", request.RevocationId);
        }

        var (process, leaver, viewer) = loaded.Value;
        var it = await departments.FindAsync(DepartmentCodes.InformationTechnology, cancellationToken);
        if (it is null || !viewer.WorksFor(it.Id) || viewer.Self?.Id == leaver.Id)
        {
            return Fail.Denied<AccessRevocationResponse>("Only IT can confirm that an account is locked.");
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<AccessRevocationResponse>("The case is closed.");
        }

        var now = clock.UtcNow;
        var completed = access.Complete(request.Body.Note, user.UserId, schedule.LocalDate(now), process.LastWorkingDay, now);
        if (completed.IsFailure)
        {
            return Fail.Forward<AccessRevocationResponse>(completed);
        }

        if (access.LedgerCode is { } code)
        {
            await ledger.MarkReturnedAsync(code, user.UserId, now, cancellationToken);
        }

        audit.Add("ACCOUNT_LOCKED", "access_revocation", access.Id, access.System);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([access.DoneBy], cancellationToken)).ToResponse(access));
    }
}

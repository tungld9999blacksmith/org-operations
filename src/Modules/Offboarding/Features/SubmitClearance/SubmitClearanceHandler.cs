using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.SubmitClearance;

internal sealed class SubmitClearanceHandler(
    CaseScope scope, IRecordRepository records, INotifier notifier, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<SubmitClearanceCommand, Result<ClearanceResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead, OffboardingRoles.CbStaff];

    public async Task<Result<ClearanceResponse>> Handle(SubmitClearanceCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<ClearanceResponse>("Only the asked department can answer a clearance.");
        }

        var clearance = await records.FindAsync<Clearance>(request.ClearanceId, cancellationToken);
        var loaded = clearance is null
            ? null
            : await scope.LoadLeaverAsync(clearance.LeaverId, Roles, (v, _) => v.Department is not null, cancellationToken);
        if (clearance is null || loaded!.IsFailure)
        {
            return Fail.NotFound<ClearanceResponse>("Clearance", request.ClearanceId);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!viewer.WorksFor(clearance.DepartmentId) || viewer.Self?.Id == leaver.Id)
        {
            return Fail.Denied<ClearanceResponse>("Only the asked department can answer this clearance.");
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<ClearanceResponse>("The case is closed.");
        }

        var body = request.Body;
        if (body.EvidenceFileId is { } fileId && !await records.AllFilesExistAsync([fileId], cancellationToken))
        {
            return Fail.Invalid<ClearanceResponse>("The evidence file does not exist.", "evidenceFileId");
        }

        var submitted = clearance.Submit(body.Result, body.Amount, body.Basis, body.EvidenceFileId, body.Disputed == true, user.UserId, clock.UtcNow);
        if (submitted.IsFailure)
        {
            return Fail.Forward<ClearanceResponse>(submitted);
        }

        var others = await records.ListAsync<Clearance>([leaver.Id], cancellationToken);
        if (others.All(c => c.Id == clearance.Id || c.IsAnswered))
        {
            notifier.ToRole(OffboardingRoles.CbStaff, "CLEARANCE_COMPLETE", $"Every department answered the clearance of {leaver.FullName}",
                Links.Case(process.Id));
        }

        audit.Add("CLEARANCE_SUBMITTED", "clearance", clearance.Id, ApiNames.Of(clearance.Status));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([clearance.RespondedBy], cancellationToken)).ToResponse(clearance));
    }
}

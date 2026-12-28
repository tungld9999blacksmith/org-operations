namespace HRM.Offboarding.Features.AddLeavers;

internal sealed class AddLeaversHandler(
    CaseScope scope, LeaverDrafts leaverDrafts, RecoveryPlanner recovery, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<AddLeaversCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(AddLeaversCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "add leavers", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(loaded);
        }

        var drafts = await leaverDrafts.FromBodiesAsync(request.Body.Leavers, cancellationToken);
        if (drafts.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(drafts);
        }

        var process = loaded.Value;
        var before = process.Leavers.ToList();
        var added = process.AddLeavers(drafts.Value, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return Fail.Forward<CaseDetailResponse>(added);
        }

        if (await leaverDrafts.FindOpenCaseAsync(drafts.Value, cancellationToken) is { } open)
        {
            return Result<CaseDetailResponse>.Failure(open.Code, open);
        }

        if (await recovery.AddAsync(process, process.Leavers.Except(before).ToList(), cancellationToken) is { } missing)
        {
            return Result<CaseDetailResponse>.Failure(missing.Code, missing);
        }

        audit.Add("LEAVERS_ADDED", "offboarding_case", process.Id, $"{drafts.Value.Count} leavers");
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await responses.DetailAsync(process, cancellationToken));
    }
}

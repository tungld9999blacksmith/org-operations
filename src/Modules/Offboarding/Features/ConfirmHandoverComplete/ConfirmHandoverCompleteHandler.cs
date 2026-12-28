namespace HRM.Offboarding.Features.ConfirmHandoverComplete;

internal sealed class ConfirmHandoverCompleteHandler(
    CaseScope scope, IRecordRepository records, HandoverLists lists, CaseNotices notices, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user,
    IClock clock)
    : IRequestHandler<ConfirmHandoverCompleteCommand, Result<HandoverListResponse>>
{
    public async Task<Result<HandoverListResponse>> Handle(ConfirmHandoverCompleteCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, [OffboardingRoles.LineManager], (v, l) => v.Manages(l), cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<HandoverListResponse>(loaded);
        }

        var (process, leaver, _) = loaded.Value;
        if (leaver.HandoverConfirmedAt is null)
        {
            if (!process.AcceptsWork)
            {
                return Fail.Conflict<HandoverListResponse>("The case is closed.");
            }

            var items = await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken);
            var open = items.Where(i => i.Status != HandoverStatus.Accepted)
                .Select(i => new Error(ErrorCodes.HandoverItemsOpen, $"\"{i.Title}\" is not accepted yet.", $"item:{i.Id}")).ToList();
            if (items.Count == 0)
            {
                open.Add(new Error(ErrorCodes.HandoverItemsOpen, "There is no handover item. Add at least one.", $"leaver:{leaver.Id}"));
            }

            if (open.Count > 0)
            {
                return Result<HandoverListResponse>.Failure(ErrorCodes.HandoverItemsOpen, open.ToArray());
            }

            process.ConfirmHandover(leaver, user.UserId, clock.UtcNow);
            notices.ToHr("HANDOVER_CONFIRMED", $"The handover of {leaver.FullName} is confirmed", Links.Case(process.Id));
            audit.Add("HANDOVER_CONFIRMED", "offboarding_leaver", leaver.Id);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(await lists.ToResponseAsync(leaver, cancellationToken));
    }
}

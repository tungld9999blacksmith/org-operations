using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.SendHandoverItems;

internal sealed class SendHandoverItemsHandler(
    CaseScope scope, IRecordRepository records, HandoverLists lists, INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user,
    IClock clock)
    : IRequestHandler<SendHandoverItemsCommand, Result<HandoverListResponse>>
{
    public async Task<Result<HandoverListResponse>> Handle(SendHandoverItemsCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, HandoverLists.WriterRoles, HandoverLists.CanWrite, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<HandoverListResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!process.AcceptsWork)
        {
            return Fail.Conflict<HandoverListResponse>("The case is closed.");
        }

        var all = await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken);
        var wanted = request.Body.ItemIds?.Distinct().ToList();
        if (wanted?.Any(id => all.All(i => i.Id != id)) == true)
        {
            return Fail.Invalid<HandoverListResponse>("Select items of this leaver.", "itemIds");
        }

        var items = wanted is null ? all.Where(i => i.Status == HandoverStatus.Draft).ToList() : all.Where(i => wanted.Contains(i.Id)).ToList();
        if (items.Count == 0)
        {
            return Fail.Of<HandoverListResponse>(ErrorCodes.HandoverItemsOpen, "There is no draft item to send. Add an item first.", $"leaver:{leaver.Id}");
        }

        var now = clock.UtcNow;
        var notDraft = items.Where(i => !i.Send(user.UserId, now)).ToList();
        if (notDraft.Count > 0)
        {
            return Result<HandoverListResponse>.Failure(ErrorCodes.HandoverItemsOpen, notDraft
                .Select(i => new Error(ErrorCodes.HandoverItemsOpen, $"\"{i.Title}\" is not a draft. Change it before you send it again.", $"item:{i.Id}"))
                .ToArray());
        }

        foreach (var receiver in items.GroupBy(i => i.ReceiverId))
        {
            notifier.ToUser(receiver.Key, "HANDOVER_SENT", $"{leaver.FullName} hands over {receiver.Count()} items to you", Links.HandoverInbox);
        }

        audit.Add("HANDOVER_SENT", "offboarding_leaver", leaver.Id, $"{items.Count} items", onBehalf: viewer.Self?.Id != leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(await lists.ToResponseAsync(leaver, cancellationToken));
    }
}

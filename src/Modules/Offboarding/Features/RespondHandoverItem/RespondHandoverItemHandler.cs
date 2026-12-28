using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.RespondHandoverItem;

internal sealed class RespondHandoverItemHandler(
    IRecordRepository records, IOffboardingRepository processes, INotifier notifier, IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<RespondHandoverItemCommand, Result<HandoverItemResponse>>
{
    public async Task<Result<HandoverItemResponse>> Handle(RespondHandoverItemCommand request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.HandoverReceiver))
        {
            return Fail.Denied<HandoverItemResponse>("Only the receiver can answer.");
        }

        var item = await records.FindAsync<HandoverItem>(request.ItemId, cancellationToken);
        var process = item is null ? null : await processes.FindByLeaverAsync(item.LeaverId, cancellationToken);
        if (item is null || process is not { IsPublished: true } || process.FindLeaver(item.LeaverId) is not { } leaver)
        {
            return Fail.NotFound<HandoverItemResponse>("Handover item", request.ItemId);
        }

        if (item.ReceiverId != user.UserId)
        {
            return Fail.Denied<HandoverItemResponse>("This item is handed over to somebody else.");
        }

        if (item.Status == HandoverStatus.Draft)
        {
            return Fail.NotFound<HandoverItemResponse>("Handover item", request.ItemId);
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<HandoverItemResponse>("The case is closed.");
        }

        var responded = item.Respond(request.Body.Action, request.Body.Text, user.UserId, clock.UtcNow);
        if (responded.IsFailure)
        {
            return Fail.Forward<HandoverItemResponse>(responded);
        }

        var title = item.Status switch
        {
            HandoverStatus.Accepted => $"Accepted: {item.Title}",
            HandoverStatus.Questioned => $"The receiver has a question: {item.Title}",
            _ => $"Returned: {item.Title}",
        };
        notifier.ToUser(leaver.EmployeeId, "HANDOVER_ANSWERED", title, Links.LeaverHome);
        if (leaver.ManagerId is { } managerId)
        {
            notifier.ToUser(managerId, "HANDOVER_ANSWERED", title, Links.Case(process.Id));
        }

        audit.Add($"HANDOVER_{ApiNames.Of(item.Status)}", "handover_item", item.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([item.ReceiverId], cancellationToken)).ToResponse(item));
    }
}

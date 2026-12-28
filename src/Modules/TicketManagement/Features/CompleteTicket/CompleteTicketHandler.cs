using HRM.Assets.Interfaces;
using HRM.Notifications.Interfaces;

namespace HRM.TicketManagement.Features.CompleteTicket;

internal sealed class CompleteTicketHandler(
    TicketScope scope, TicketWorkflow workflow, IAssetLedger ledger, INotifier notifier, ICurrentUser user, IClock clock)
    : IRequestHandler<CompleteTicketCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(CompleteTicketCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadAsync(request.TicketId, TicketRoles.Support, cancellationToken);
        if (loaded.IsFailure)
        {
            return TicketWorkflow.Fail(loaded);
        }

        var ticket = loaded.Value.Ticket;
        var now = clock.UtcNow;
        var completed = ticket.Complete(request.AssetCodes.Select(a => (a.PersonId, a.AssetCode)).ToList(), request.Note, user.UserId, now);
        if (completed.IsFailure)
        {
            return TicketWorkflow.Fail(completed);
        }

        // Nothing is saved on the failure paths below, so the changed aggregate is simply dropped with the request.
        var callback = workflow.CallbackOf(ticket);
        if (callback is not null && ticket.Kind != TicketKind.Recovery)
        {
            if (!callback.IssuesAssets && request.AssetCodes.Count > 0)
            {
                return Result<ExecutionTicketResponse>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "This ticket does not issue assets. Remove the asset codes.", "assetCodes"));
            }

            var open = await callback.GetOpenOutcomesAsync(ticket.SourceRef, ticket.AssigneeId, ticket.DepartmentId, cancellationToken);
            if (open.Count > 0)
            {
                return Result<ExecutionTicketResponse>.Failure(ErrorCodes.OutcomesOpen, open
                    .Select(o => new Error(ErrorCodes.OutcomesOpen, $"Complete the outcome \"{o.Text}\" first.", $"outcome:{o.Id}"))
                    .ToArray());
            }

            var blockers = await callback.GetBlockersAsync(
                ticket.SourceModule, ticket.SourceRef, ticket.AssigneeId, ticket.DepartmentId, cancellationToken);
            if (blockers.Count > 0)
            {
                return Result<ExecutionTicketResponse>.Failure(ErrorCodes.OutcomesOpen, blockers.ToArray());
            }
        }

        if (ticket.Kind == TicketKind.Recovery)
        {
            foreach (var assetCode in ticket.People.Select(p => p.Value).OfType<string>())
            {
                await ledger.MarkReturnedAsync(assetCode, user.UserId, now, cancellationToken);
            }
        }
        else
        {
            var issued = ticket.People.Where(p => p.AssetCode is not null).ToList();
            var inUse = await ledger.FindInUseAsync(issued.Select(p => p.AssetCode!).ToList(), cancellationToken);
            if (inUse.Count > 0)
            {
                return Result<ExecutionTicketResponse>.Failure(ErrorCodes.BusinessConflict, issued
                    .Where(p => inUse.Contains(p.AssetCode!))
                    .Select(p => new Error(ErrorCodes.BusinessConflict, $"Asset {p.AssetCode} is already issued. Enter another code.", $"person:{p.PersonId}"))
                    .ToArray());
            }

            foreach (var person in issued)
            {
                ledger.Record(new AssetIssue(AssetHolder.OnboardingPerson(person.PersonId), AssetKinds.Equipment, person.AssetCode!, ticket.Id, user.UserId, now));
            }
        }

        if (callback is not null)
        {
            notifier.ToRole(callback.HrRole, "TICKET_COMPLETED", $"{ticket.Code} is done: {ticket.Title}", callback.ProcessLink(ticket.ProcessId));
        }

        return await workflow.FinishAsync(ticket, completed, TicketChangeKind.Completed, request.Note, cancellationToken);
    }
}

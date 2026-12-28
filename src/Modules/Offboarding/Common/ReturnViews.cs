namespace HRM.Offboarding.Common;

/// <summary>Return items as responses, with the ticket that handles each of them.</summary>
internal sealed class ReturnViews(IExecutionTickets tickets, ResponseBuilder responses)
{
    public async Task<IReadOnlyList<ReturnItemResponse>> ToResponsesAsync(
        OffboardingProcess process, IReadOnlyList<ReturnItem> items, CancellationToken cancellationToken)
    {
        var all = process.IsPublished ? await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken) : [];
        var stepDepartments = process.ActiveSteps.Where(s => s.Purpose == StepPurpose.Recovery).ToDictionary(s => s.Id, s => s.OwnerDepartmentId);
        var mapper = await responses.RecordsAsync(items.SelectMany(i => new[] { i.ReceivedBy, i.AddedManuallyBy }), cancellationToken);
        return items.Select(i => mapper.ToResponse(i, TicketOf(i))).ToList();

        // A compensation ticket is about this item only, so it comes before the recovery ticket of the department.
        long? TicketOf(ReturnItem item) =>
            all.Where(t => t.SourceModule == StepTickets.CompensationModule && t.SourceRef == item.Id).Max(t => (long?)t.Id)
            ?? all.Where(t => t.SourceModule == StepTickets.StepModule && stepDepartments.TryGetValue(t.SourceRef, out var owner)
                              && (t.DepartmentId ?? owner) == item.DepartmentId).Max(t => (long?)t.Id);
    }
}

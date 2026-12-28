using HRM.Organization.Interfaces;

namespace HRM.TicketManagement.Common;

/// <summary>Builds the API shape: resolves names and asks the source module for the outcomes of the step.</summary>
internal sealed class TicketViews(
    IExecutionTicketRepository tickets, IOrganizationDirectory directory, IEnumerable<IStepTicketCallback> callbacks,
    IClock clock, TicketClock ticketClock) : ITicketViews
{
    public async Task<ExecutionTicketResponse?> GetAsync(long ticketId, CancellationToken cancellationToken) =>
        await tickets.FindAsync(ticketId, cancellationToken) is { } ticket ? (await ToResponsesAsync([ticket], cancellationToken))[0] : null;

    public async Task<IReadOnlyList<ExecutionTicketResponse>> ToResponsesAsync(
        IReadOnlyList<ExecutionTicket> items, CancellationToken cancellationToken)
    {
        var people = await directory.GetEmployeesAsync(
            items.SelectMany(t => t.History.Select(h => h.ActorId)).Concat(items.Select(t => t.AssigneeId).OfType<long>()), cancellationToken);
        var departments = (await directory.ListDepartmentsAsync(cancellationToken)).ToDictionary(d => d.Id, d => d.Name);

        var outcomes = new Dictionary<(string, long), IReadOnlyList<OutcomeResponse>>();
        foreach (var group in items.Where(t => t.Kind != TicketKind.Recovery).GroupBy(t => t.SourceModule))
        {
            if (callbacks.FirstOrDefault(c => c.Handles(group.Key)) is not { } callback)
            {
                continue;
            }

            foreach (var (sourceRef, list) in await callback.GetOutcomesAsync(group.Select(t => t.SourceRef).Distinct().ToList(), cancellationToken))
            {
                outcomes[(group.Key, sourceRef)] = list;
            }
        }

        var now = clock.UtcNow;
        return items.Select(t => new ExecutionTicketResponse(
            t.Id, t.Code, t.Title, t.ProcessName,
            t.Kind == TicketKind.Recovery || callbacks.FirstOrDefault(c => c.Handles(t.SourceModule))?.RefersToStep(t.SourceModule) == false
                ? null
                : t.SourceRef,
            t.Status, t.Kind,
            t.AssigneeId is { } a ? people.GetValueOrDefault(a)?.FullName : null,
            t.DepartmentId is { } d ? departments.GetValueOrDefault(d) : null,
            t.AcceptDueAt, t.When, t.Place, t.Description,
            t.People.Select(p => new TicketPersonResponse(p.PersonId, p.Name, p.JobTitle, p.Value, p.AssetCode)).ToList(),
            outcomes.GetValueOrDefault((t.SourceModule, t.SourceRef)) ?? [],
            t.History.OrderByDescending(h => h.At).ThenByDescending(h => h.Id)
                .Select(h => new TicketHistoryResponse(people.GetValueOrDefault(h.ActorId)?.FullName, ApiAction(h.Action), h.Note, h.At)).ToList(),
            t.DueAt,
            TimeStatusCalculator.Calculate(t.DueAt, t.ClosedAt, now, ticketClock.DueSoonWindow),
            t.Status == TicketStatus.Done ? t.ClosedAt : null)).ToList();
    }

    private static string ApiAction(TicketAction action) => System.Text.Json.JsonNamingPolicy.SnakeCaseUpper.ConvertName(action.ToString());
}

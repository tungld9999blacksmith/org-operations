namespace HRM.TicketManagement.Interfaces;

/// <summary>
/// Implemented by the module that owns the step a ticket was created from. Runs inside the ticket transaction and must not save.
/// Implementations must not depend on <see cref="IExecutionTickets"/> or <see cref="ITicketViews"/> (it would be circular).
/// </summary>
public interface IStepTicketCallback
{
    bool Handles(string sourceModule);

    /// <summary>Role told when a ticket is completed or declined.</summary>
    string HrRole { get; }

    /// <summary>Page of the process in the web app, used in notifications.</summary>
    string ProcessLink(long processId);

    /// <summary>False when the source is not a step, so the ticket is shown without a step ID.</summary>
    bool RefersToStep(string sourceModule) => true;

    /// <summary>False when the module does not issue assets: asset codes on its tickets are refused.</summary>
    bool IssuesAssets => true;

    /// <summary>What still has to be recorded before the ticket can be closed, for example assets that were not returned. Empty: nothing.</summary>
    Task<IReadOnlyList<Error>> GetBlockersAsync(
        string sourceModule, long sourceRef, long? assigneeId, long? departmentId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Error>>([]);

    Task<IReadOnlyDictionary<long, IReadOnlyList<OutcomeResponse>>> GetOutcomesAsync(
        IReadOnlyCollection<long> sourceRefs, CancellationToken cancellationToken);

    /// <summary>Open outcomes that belong to the side holding the ticket (BR-ONB-15). Not empty → the ticket cannot be closed.</summary>
    Task<IReadOnlyList<OutcomeResponse>> GetOpenOutcomesAsync(
        long sourceRef, long? assigneeId, long? departmentId, CancellationToken cancellationToken);

    Task OnChangedAsync(TicketChange change, CancellationToken cancellationToken);
}

public enum TicketChangeKind
{
    Accepted,
    Declined,
    Dispatched,
    Progress,
    Completed,
}

/// <param name="OtherOpenTickets">Open tickets of the same source, without this one.</param>
public sealed record TicketChange(
    TicketChangeKind Kind,
    string SourceModule,
    long SourceRef,
    string TicketCode,
    long? AssigneeId,
    long? DepartmentId,
    long ActorId,
    string? Note,
    DateTimeOffset At,
    int OtherOpenTickets);

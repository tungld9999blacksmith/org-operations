namespace HRM.TicketManagement.Interfaces;

/// <summary>
/// Implemented by the module that owns the step a ticket was created from. Runs inside the ticket transaction and must not save.
/// Implementations must not depend on <see cref="IExecutionTickets"/> or <see cref="ITicketViews"/> (it would be circular).
/// </summary>
public interface IStepTicketCallback
{
    bool Handles(string sourceModule);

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

namespace HRM.TicketManagement.Interfaces;

/// <summary>
/// Work tickets, used by process modules (ADR-025). Calls only change the shared unit of work: the caller saves, so the process
/// and its tickets change in one transaction (ADR-029).
/// </summary>
public interface IExecutionTickets
{
    /// <summary>Creates a ticket and notifies the recipient. <see cref="TicketRef.Id"/> is set after the caller saves.</summary>
    Task<TicketRef> CreateAsync(TicketRequest request, CancellationToken cancellationToken);

    /// <param name="sourceModules">Process ids are only unique inside one module, so the caller names its own source modules.</param>
    Task<IReadOnlyList<TicketSummary>> ListByProcessAsync(
        IReadOnlyCollection<string> sourceModules, long processId, CancellationToken cancellationToken);

    /// <summary>Open tickets of every process, for the overdue board and the reminder job.</summary>
    /// <param name="sourceModules">Null: the tickets of every module.</param>
    Task<IReadOnlyList<TicketSummary>> ListOpenAsync(IReadOnlyCollection<string>? sourceModules, CancellationToken cancellationToken);

    /// <summary>Closes the open tickets of a source as DECLINED with a system reason (for example when the owner changes).</summary>
    Task CancelOpenAsync(string sourceModule, long sourceRef, string reason, CancellationToken cancellationToken);

    /// <summary>Takes a person off every open ticket of the process; a ticket with nobody left is closed.</summary>
    Task RemovePersonAsync(
        IReadOnlyCollection<string> sourceModules, long processId, long personId, string reason, CancellationToken cancellationToken);

    /// <summary>Moves the deadline and schedule of the open tickets of a source, and tells the assignee.</summary>
    Task RescheduleAsync(string sourceModule, long sourceRef, DateTimeOffset dueAt, string? when, CancellationToken cancellationToken);
}

/// <summary>Reads a ticket in the API shape. Separate from <see cref="IExecutionTickets"/> because it asks the source module for outcomes.</summary>
public interface ITicketViews
{
    Task<ExecutionTicketResponse?> GetAsync(long ticketId, CancellationToken cancellationToken);
}

public sealed class TicketRef
{
    private readonly Func<long> _id;

    internal TicketRef(string code, Func<long> id)
    {
        Code = code;
        _id = id;
    }

    public string Code { get; }
    public long Id => _id();
}

public sealed record TicketRequest(
    string SourceModule,
    long SourceRef,
    long ProcessId,
    string ProcessName,
    TicketKind Kind,
    string Title,
    string Description,
    DescriptionSource DescriptionSource,
    long? AiSuggestionId,
    long? AssigneeId,
    long? DepartmentId,
    DateTimeOffset DueAt,
    DateTimeOffset? AcceptDueAt,
    string? When,
    string? Place,
    IReadOnlyList<TicketPersonRequest> People);

public sealed record TicketPersonRequest(long PersonId, string Name, string? JobTitle, string? Value);

public sealed record TicketSummary(
    long Id,
    string Code,
    string Title,
    TicketStatus Status,
    TicketKind Kind,
    string SourceModule,
    long SourceRef,
    long ProcessId,
    string ProcessName,
    long? AssigneeId,
    long? DepartmentId,
    DateTimeOffset? AcceptDueAt,
    DateTimeOffset DueAt,
    DateTimeOffset? CompletedAt,
    IReadOnlyList<long> PersonIds)
{
    public bool IsOpen => Status is not (TicketStatus.Declined or TicketStatus.Done);
}

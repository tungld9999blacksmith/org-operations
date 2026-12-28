namespace HRM.TicketManagement.Domain;

internal interface IExecutionTicketRepository
{
    Task<ExecutionTicket?> FindAsync(long ticketId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutionTicket>> ListOpenBySourceAsync(string sourceModule, long sourceRef, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutionTicket>> ListOpenByPersonAsync(
        IReadOnlyCollection<string> sourceModules, long processId, long personId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketSummary>> ListSummariesAsync(
        IReadOnlyCollection<string>? sourceModules, long? processId, bool openOnly, CancellationToken cancellationToken);

    Task<(IReadOnlyList<ExecutionTicket> Items, int Total)> SearchAsync(TicketSearch search, CancellationToken cancellationToken);

    void Add(ExecutionTicket ticket);

    /// <summary>Next number of the ticket code. Taken from a database sequence, so numbers can have gaps but never repeat.</summary>
    Task<long> NextNumberAsync(CancellationToken cancellationToken);
}

/// <summary>Exactly one of <paramref name="AssigneeId"/> and <paramref name="DepartmentId"/> is set.</summary>
internal sealed record TicketSearch(
    long? AssigneeId, long? DepartmentId, TimeStatus? TimeStatus, DateTimeOffset Now, TimeSpan DueSoonWindow, int Page, int PageSize);

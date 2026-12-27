namespace HRM.TicketManagement.Features.ListMyTickets;

/// <summary>Tickets of the caller (<c>MINE</c>) or of the department they lead (<c>DEPT</c>). Operation <c>listMyTickets</c>.</summary>
internal sealed record ListMyTicketsQuery(string Box, string? TimeStatus, int Page, int PageSize) : IQuery<ExecutionTicketPageResponse>;

internal static class TicketBox
{
    public const string Mine = "MINE";
    public const string Department = "DEPT";
}

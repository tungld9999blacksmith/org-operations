namespace HRM.TicketManagement.Features.DispatchTicket;

/// <summary>The lead gives a department ticket to one person of the department. Operation <c>dispatchTicket</c>.</summary>
internal sealed record DispatchTicketCommand(long TicketId, long UserId) : ICommand<ExecutionTicketResponse>;

internal sealed record DispatchTicketBody(long UserId);

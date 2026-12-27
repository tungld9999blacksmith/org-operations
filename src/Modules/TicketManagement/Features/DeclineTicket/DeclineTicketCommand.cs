namespace HRM.TicketManagement.Features.DeclineTicket;

/// <summary>The assignee declines with a reason; HR is notified and picks another owner. Operation <c>declineTicket</c>.</summary>
internal sealed record DeclineTicketCommand(long TicketId, string Reason, long? SuggestedUserId) : ICommand<ExecutionTicketResponse>;

internal sealed record DeclineTicketBody(string Reason, long? SuggestedUserId);

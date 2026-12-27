namespace HRM.TicketManagement.Features.AcceptTicket;

/// <summary>The assignee accepts the ticket (BR-ONB-17). Operation <c>acceptTicket</c>.</summary>
internal sealed record AcceptTicketCommand(long TicketId) : ICommand<ExecutionTicketResponse>;

namespace HRM.TicketManagement.Features.PostTicketProgress;

/// <summary>Adds a progress note. Onboarding also shows it on the internal channel of the case. Operation <c>postTicketProgress</c>.</summary>
internal sealed record PostTicketProgressCommand(long TicketId, string Text) : ICommand<ExecutionTicketResponse>;

internal sealed record TicketProgressBody(string Text);

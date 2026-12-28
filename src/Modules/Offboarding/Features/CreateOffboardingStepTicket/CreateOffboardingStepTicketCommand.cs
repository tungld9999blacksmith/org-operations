namespace HRM.Offboarding.Features.CreateOffboardingStepTicket;

/// <summary>Sends a ticket HR wrote for a step, with an optional email. Operation <c>createOffboardingStepTicket</c>.</summary>
internal sealed record CreateOffboardingStepTicketCommand(long CaseId, long StepId, StepTicketBody Body) : ICommand<OffboardingTicketResponse>;

using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.AcknowledgeOutcome;

/// <summary>The new hire confirms an outcome assigned to the new hires. Operation <c>acknowledgeOutcome</c>.</summary>
internal sealed record AcknowledgeOutcomeCommand(long OutcomeId) : ICommand<OutcomeResponse>;

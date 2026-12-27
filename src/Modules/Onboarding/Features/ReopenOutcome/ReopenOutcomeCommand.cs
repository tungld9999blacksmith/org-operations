using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.ReopenOutcome;

/// <summary>HR reopens a done outcome with a reason. Operation <c>reopenOutcome</c>.</summary>
internal sealed record ReopenOutcomeCommand(long OutcomeId, string Reason) : ICommand<OutcomeResponse>;

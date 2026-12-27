using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CompleteOutcome;

/// <summary>The responsible party, its lead or HR marks an outcome done (BR-ONB-15). Operation <c>completeOutcome</c>.</summary>
internal sealed record CompleteOutcomeCommand(long OutcomeId, string? Result) : ICommand<OutcomeResponse>;

/// <param name="OnBehalf">Accepted for the contract; the server decides it from the caller.</param>
internal sealed record CompleteOutcomeBody(string? Result, bool? OnBehalf);

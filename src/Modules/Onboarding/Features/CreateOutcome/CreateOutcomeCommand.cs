using System.Text.Json.Serialization;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateOutcome;

/// <summary>Adds an expected result to a step. Operation <c>createOutcome</c>.</summary>
internal sealed record CreateOutcomeCommand(long ProcessId, long StepId, OutcomeBody Outcome) : ICommand<OutcomeResponse>;

internal sealed record OutcomeBody(
    [property: JsonRequired] string Text, [property: JsonRequired] OutcomeAssigneeType AssigneeType, string? AssigneeRef);

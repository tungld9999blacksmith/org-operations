using System.Text.Json.Serialization;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateStepTicket;

/// <summary>
/// Sends a ticket HR wrote for a step, with an optional email. AI text gets here only because HR clicked Create (BR-ONB-10).
/// Operation <c>createStepTicket</c>.
/// </summary>
internal sealed record CreateStepTicketCommand(long ProcessId, long StepId, StepTicketBody Ticket) : ICommand<ExecutionTicketResponse>;

/// <param name="IncludeOutcomes">Accepted for the contract; the outcomes of the step are always shown on the ticket.</param>
/// <param name="IncludeVariants">Accepted for the contract; BR-ONB-18 always includes the values.</param>
internal sealed record StepTicketBody(
    [property: JsonRequired] StepOwnerBody Recipient,
    [property: JsonRequired] string Title,
    [property: JsonRequired] string Description,
    DescriptionSource? DescriptionSource,
    long? AiSuggestionId,
    DateTimeOffset? AcceptDueAt,
    bool? IncludeOutcomes,
    bool? IncludeVariants,
    IReadOnlyList<long>? DocumentIds,
    bool? SendEmail,
    TicketEmailBody? Email);

internal sealed record TicketEmailBody(IReadOnlyList<string>? To, IReadOnlyList<string>? Cc, string? Subject, string? Body);

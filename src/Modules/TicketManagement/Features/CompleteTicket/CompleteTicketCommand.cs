namespace HRM.TicketManagement.Features.CompleteTicket;

/// <summary>
/// Closes the ticket: asset codes (BR-ONB-05), own outcomes (BR-ONB-15) and the asset ledger in one transaction.
/// Operation <c>completeTicket</c>.
/// </summary>
internal sealed record CompleteTicketCommand(long TicketId, IReadOnlyList<AssetCodeBody> AssetCodes, string? Note)
    : ICommand<ExecutionTicketResponse>;

internal sealed record CompleteTicketBody(IReadOnlyList<AssetCodeBody>? AssetCodes, string? Note);

internal sealed record AssetCodeBody(long PersonId, string AssetCode);

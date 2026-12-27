namespace HRM.TicketManagement.Features.DeclineTicket;

internal sealed class DeclineTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/decline",
                async (long ticketId, DeclineTicketBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new DeclineTicketCommand(ticketId, body.Reason, body.SuggestedUserId), cancellationToken)).ToHttpResult())
            .WithName("declineTicket")
            .WithTags("Tickets")
            .Produces<ExecutionTicketResponse>()
            .RequireAuthorization();
}

namespace HRM.TicketManagement.Features.DispatchTicket;

internal sealed class DispatchTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/dispatch",
                async (long ticketId, DispatchTicketBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new DispatchTicketCommand(ticketId, body.UserId), cancellationToken)).ToHttpResult())
            .WithName("dispatchTicket")
            .WithTags("Tickets")
            .Produces<ExecutionTicketResponse>()
            .RequireAuthorization();
}

namespace HRM.TicketManagement.Features.AcceptTicket;

internal sealed class AcceptTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/accept",
                async (long ticketId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AcceptTicketCommand(ticketId), cancellationToken)).ToHttpResult())
            .WithName("acceptTicket")
            .WithTags("Tickets")
            .Produces<ExecutionTicketResponse>()
            .RequireAuthorization();
}

namespace HRM.TicketManagement.Features.CompleteTicket;

internal sealed class CompleteTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/complete",
                async (long ticketId, CompleteTicketBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CompleteTicketCommand(ticketId, body.AssetCodes ?? [], body.Note), cancellationToken)).ToHttpResult())
            .WithName("completeTicket")
            .WithTags("Tickets")
            .Produces<ExecutionTicketResponse>()
            .RequireAuthorization();
}

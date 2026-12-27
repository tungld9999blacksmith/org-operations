namespace HRM.TicketManagement.Features.PostTicketProgress;

internal sealed class PostTicketProgressEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/progress",
                async (long ticketId, TicketProgressBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PostTicketProgressCommand(ticketId, body.Text), cancellationToken))
                        .ToHttpResult(ticket => Results.Created((string?)null, ticket)))
            .WithName("postTicketProgress")
            .WithTags("Tickets")
            .Produces<ExecutionTicketResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

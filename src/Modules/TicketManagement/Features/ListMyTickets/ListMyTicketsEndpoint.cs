namespace HRM.TicketManagement.Features.ListMyTickets;

internal sealed class ListMyTicketsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/tickets/execution",
                async (ISender sender, CancellationToken cancellationToken, string box = TicketBox.Mine, string? timeStatus = null,
                        int page = 1, int pageSize = 20) =>
                    (await sender.Send(new ListMyTicketsQuery(box, timeStatus, page, pageSize), cancellationToken)).ToHttpResult())
            .WithName("listMyTickets")
            .WithTags("Tickets")
            .Produces<ExecutionTicketPageResponse>()
            .RequireAuthorization();
}

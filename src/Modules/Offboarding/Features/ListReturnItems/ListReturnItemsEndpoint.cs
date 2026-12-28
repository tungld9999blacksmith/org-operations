namespace HRM.Offboarding.Features.ListReturnItems;

internal sealed class ListReturnItemsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/leavers/{leaverId:long}/returns",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListReturnItemsQuery(leaverId), cancellationToken)).ToHttpResult())
            .WithName("listReturnItems")
            .WithTags("Recovery")
            .Produces<ReturnListResponse>()
            .RequireAuthorization();
}

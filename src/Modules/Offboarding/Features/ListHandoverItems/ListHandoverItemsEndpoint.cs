namespace HRM.Offboarding.Features.ListHandoverItems;

internal sealed class ListHandoverItemsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/leavers/{leaverId:long}/handover",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListHandoverItemsQuery(leaverId), cancellationToken)).ToHttpResult())
            .WithName("listHandoverItems")
            .WithTags("Handover")
            .Produces<HandoverListResponse>()
            .RequireAuthorization();
}

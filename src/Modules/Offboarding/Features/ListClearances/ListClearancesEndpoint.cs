namespace HRM.Offboarding.Features.ListClearances;

internal sealed class ListClearancesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/leavers/{leaverId:long}/clearances",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListClearancesQuery(leaverId), cancellationToken)).ToHttpResult())
            .WithName("listClearances")
            .WithTags("Clearance & Settlement")
            .Produces<ClearanceListResponse>()
            .RequireAuthorization();
}

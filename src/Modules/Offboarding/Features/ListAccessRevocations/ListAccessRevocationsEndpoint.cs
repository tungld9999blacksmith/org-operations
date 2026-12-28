namespace HRM.Offboarding.Features.ListAccessRevocations;

internal sealed class ListAccessRevocationsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/leavers/{leaverId:long}/access",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListAccessRevocationsQuery(leaverId), cancellationToken)).ToHttpResult())
            .WithName("listAccessRevocations")
            .WithTags("Recovery")
            .Produces<AccessListResponse>()
            .RequireAuthorization();
}

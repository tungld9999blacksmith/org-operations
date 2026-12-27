namespace HRM.Onboarding.Features.GetMyPortal;

internal sealed class GetMyPortalEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/portal/me", async (ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new GetMyPortalQuery(), cancellationToken)).ToHttpResult())
            .WithName("getMyPortal")
            .WithTags("Portal")
            .Produces<PortalHomeResponse>()
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.GetMyOffboarding;

internal sealed class GetMyOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/my-offboarding",
                async (ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetMyOffboardingQuery(), cancellationToken)).ToHttpResult())
            .WithName("getMyOffboarding")
            .WithTags("Portal")
            .Produces<LeaverHomeResponse>()
            .RequireAuthorization();
}

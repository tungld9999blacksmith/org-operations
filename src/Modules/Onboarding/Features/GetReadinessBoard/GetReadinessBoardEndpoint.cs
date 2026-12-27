namespace HRM.Onboarding.Features.GetReadinessBoard;

internal sealed class GetReadinessBoardEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/board", async (string? timeStatus, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new GetReadinessBoardQuery(timeStatus), cancellationToken)).ToHttpResult())
            .WithName("getReadinessBoard")
            .WithTags("Cases")
            .Produces<ReadinessBoardResponse>()
            .RequireAuthorization();
}

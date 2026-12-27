namespace HRM.Onboarding.Features.ListSessions;

internal sealed class ListSessionsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/sessions",
                async (DateTimeOffset from, DateTimeOffset to, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListSessionsQuery(from, to), cancellationToken)).ToHttpResult())
            .WithName("listSessions")
            .WithTags("Sessions")
            .Produces<SessionListResponse>()
            .RequireAuthorization();
}

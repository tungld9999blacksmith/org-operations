namespace HRM.Onboarding.Features.CreateSession;

internal sealed class CreateSessionEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/sessions", async (SessionBody body, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new CreateSessionCommand(body.Title, body.StartAt, body.EndAt, body.Room, body.CaseIds ?? []), cancellationToken))
                    .ToHttpResult(session => Results.Created((string?)null, session)))
            .WithName("createSession")
            .WithTags("Sessions")
            .Produces<SessionResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

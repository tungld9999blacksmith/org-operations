namespace HRM.Onboarding.Features.PostTrackMessage;

internal sealed class PostTrackMessageEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/cases/{caseId:long}/messages",
                async (long caseId, TrackMessageBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PostTrackMessageCommand(caseId, body.Channel, body.Text, body.ItemCode), cancellationToken))
                        .ToHttpResult(message => Results.Created((string?)null, message)))
            .WithName("postTrackMessage")
            .WithTags("Cases")
            .Produces<TrackMessageResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

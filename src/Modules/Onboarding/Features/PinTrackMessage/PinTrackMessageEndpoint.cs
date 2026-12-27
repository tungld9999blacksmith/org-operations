namespace HRM.Onboarding.Features.PinTrackMessage;

internal sealed class PinTrackMessageEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/cases/{caseId:long}/messages/{messageId:long}/pin",
                async (long caseId, long messageId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PinTrackMessageCommand(caseId, messageId), cancellationToken)).ToHttpResult())
            .WithName("pinTrackMessage")
            .WithTags("Cases")
            .Produces<TrackMessageResponse>()
            .RequireAuthorization();
}

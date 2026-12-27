namespace HRM.Onboarding.Features.ListTrackMessages;

internal sealed class ListTrackMessagesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/cases/{caseId:long}/messages",
                async (long caseId, string? channel, ISender sender, CancellationToken cancellationToken, int page = 1, int pageSize = 20) =>
                    (await sender.Send(new ListTrackMessagesQuery(caseId, channel, page, pageSize), cancellationToken)).ToHttpResult())
            .WithName("listTrackMessages")
            .WithTags("Cases")
            .Produces<MessagePageResponse>()
            .RequireAuthorization();
}

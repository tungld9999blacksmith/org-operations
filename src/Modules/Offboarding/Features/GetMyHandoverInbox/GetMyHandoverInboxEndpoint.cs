namespace HRM.Offboarding.Features.GetMyHandoverInbox;

internal sealed class GetMyHandoverInboxEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/handover/inbox",
                async (ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetMyHandoverInboxQuery(), cancellationToken)).ToHttpResult())
            .WithName("getMyHandoverInbox")
            .WithTags("Portal")
            .Produces<ReceiverHomeResponse>()
            .RequireAuthorization();
}

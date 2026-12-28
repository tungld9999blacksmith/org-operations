namespace HRM.Offboarding.Features.UpdateHandoverItem;

internal sealed class UpdateHandoverItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPatch("/offboarding/handover/{itemId:long}",
                async (long itemId, HandoverItemBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateHandoverItemCommand(itemId, body), cancellationToken)).ToHttpResult())
            .WithName("updateHandoverItem")
            .WithTags("Handover")
            .Produces<HandoverItemResponse>()
            .RequireAuthorization();
}

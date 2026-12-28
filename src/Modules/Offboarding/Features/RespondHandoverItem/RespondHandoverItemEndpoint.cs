namespace HRM.Offboarding.Features.RespondHandoverItem;

internal sealed class RespondHandoverItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/handover/{itemId:long}/response",
                async (long itemId, HandoverResponseBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RespondHandoverItemCommand(itemId, body), cancellationToken)).ToHttpResult())
            .WithName("respondHandoverItem")
            .WithTags("Handover")
            .Produces<HandoverItemResponse>()
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.SendHandoverItems;

internal sealed class SendHandoverItemsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/handover/send",
                async (long leaverId, HandoverSendBody? body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new SendHandoverItemsCommand(leaverId, body ?? new HandoverSendBody(null)), cancellationToken)).ToHttpResult())
            .WithName("sendHandoverItems")
            .WithTags("Handover")
            .Produces<HandoverListResponse>()
            .RequireAuthorization();
}

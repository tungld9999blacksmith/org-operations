namespace HRM.Offboarding.Features.CreateHandoverItem;

internal sealed class CreateHandoverItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/handover",
                async (long leaverId, HandoverItemBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateHandoverItemCommand(leaverId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createHandoverItem")
            .WithTags("Handover")
            .Produces<HandoverItemResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

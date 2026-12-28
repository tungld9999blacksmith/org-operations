namespace HRM.Offboarding.Features.GetSettlementInput;

internal sealed class GetSettlementInputEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/leavers/{leaverId:long}/settlement",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetSettlementInputQuery(leaverId), cancellationToken)).ToHttpResult())
            .WithName("getSettlementInput")
            .WithTags("Clearance & Settlement")
            .Produces<SettlementInputResponse>()
            .RequireAuthorization();
}

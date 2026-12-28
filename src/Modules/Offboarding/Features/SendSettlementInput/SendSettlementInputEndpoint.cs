namespace HRM.Offboarding.Features.SendSettlementInput;

internal sealed class SendSettlementInputEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/settlement/send",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new SendSettlementInputCommand(leaverId), cancellationToken)).ToHttpResult())
            .WithName("sendSettlementInput")
            .WithTags("Clearance & Settlement")
            .Produces<SettlementInputResponse>()
            .RequireAuthorization();
}

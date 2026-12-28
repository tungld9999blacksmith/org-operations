namespace HRM.Offboarding.Features.ConfirmHandoverComplete;

internal sealed class ConfirmHandoverCompleteEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/handover/complete",
                async (long leaverId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ConfirmHandoverCompleteCommand(leaverId), cancellationToken)).ToHttpResult())
            .WithName("confirmHandoverComplete")
            .WithTags("Handover")
            .Produces<HandoverListResponse>()
            .RequireAuthorization();
}

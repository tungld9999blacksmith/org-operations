namespace HRM.Offboarding.Features.WithdrawResignationRequest;

internal sealed class WithdrawResignationRequestEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/resignations/{resignationId:long}/withdraw",
                async (long resignationId, WithdrawBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new WithdrawResignationRequestCommand(resignationId, body), cancellationToken)).ToHttpResult())
            .WithName("withdrawResignationRequest")
            .WithTags("Resignations")
            .Produces<ResignationResponse>()
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.DecideResignationRequest;

internal sealed class DecideResignationRequestEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/resignations/{resignationId:long}/decision",
                async (long resignationId, ResignationDecisionBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new DecideResignationRequestCommand(resignationId, body), cancellationToken)).ToHttpResult())
            .WithName("decideResignationRequest")
            .WithTags("Resignations")
            .Produces<ResignationResponse>()
            .RequireAuthorization();
}

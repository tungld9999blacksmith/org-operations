namespace HRM.Offboarding.Features.GetResignationRequest;

internal sealed class GetResignationRequestEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/resignations/{resignationId:long}",
                async (long resignationId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetResignationRequestQuery(resignationId), cancellationToken)).ToHttpResult())
            .WithName("getResignationRequest")
            .WithTags("Resignations")
            .Produces<ResignationResponse>()
            .RequireAuthorization();
}

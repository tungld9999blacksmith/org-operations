namespace HRM.Offboarding.Features.CreateResignationRequest;

internal sealed class CreateResignationRequestEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/resignations",
                async (ResignationCreateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateResignationRequestCommand(body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createResignationRequest")
            .WithTags("Resignations")
            .Produces<ResignationResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.CreateOffboarding;

internal sealed class CreateOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases",
                async (CaseCreateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingCommand(body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboarding")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

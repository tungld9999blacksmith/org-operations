namespace HRM.Onboarding.Features.CloseCase;

internal sealed class CloseCaseEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/cases/{caseId:long}/close", async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new CloseCaseCommand(caseId), cancellationToken)).ToHttpResult())
            .WithName("closeCase")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}

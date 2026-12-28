namespace HRM.Offboarding.Features.PublishOffboarding;

internal sealed class PublishOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/publish",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PublishOffboardingCommand(caseId), cancellationToken)).ToHttpResult())
            .WithName("publishOffboarding")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}

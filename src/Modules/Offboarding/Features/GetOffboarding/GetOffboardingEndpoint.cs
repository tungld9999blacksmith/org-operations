namespace HRM.Offboarding.Features.GetOffboarding;

internal sealed class GetOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases/{caseId:long}",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetOffboardingQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("getOffboarding")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}

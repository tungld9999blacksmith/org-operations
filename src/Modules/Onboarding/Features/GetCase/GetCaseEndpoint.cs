namespace HRM.Onboarding.Features.GetCase;

internal sealed class GetCaseEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/cases/{caseId:long}", async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new GetCaseQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("getCase")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.UpdateOffboarding;

internal sealed class UpdateOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPatch("/offboarding/cases/{caseId:long}",
                async (long caseId, CaseUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateOffboardingCommand(caseId, body), cancellationToken)).ToHttpResult())
            .WithName("updateOffboarding")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}

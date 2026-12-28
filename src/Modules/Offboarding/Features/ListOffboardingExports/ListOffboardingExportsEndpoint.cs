namespace HRM.Offboarding.Features.ListOffboardingExports;

internal sealed class ListOffboardingExportsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases/{caseId:long}/exports",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListOffboardingExportsQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("listOffboardingExports")
            .WithTags("Library")
            .Produces<OffboardingLibraryResponse>()
            .RequireAuthorization();
}

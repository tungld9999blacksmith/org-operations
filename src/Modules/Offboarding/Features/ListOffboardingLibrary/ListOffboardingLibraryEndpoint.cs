namespace HRM.Offboarding.Features.ListOffboardingLibrary;

internal sealed class ListOffboardingLibraryEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases/{caseId:long}/library",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListOffboardingLibraryQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("listOffboardingLibrary")
            .WithTags("Library")
            .Produces<OffboardingLibraryResponse>()
            .RequireAuthorization();
}

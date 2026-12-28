namespace HRM.Offboarding.Features.GetOffboardingTracker;

internal sealed class GetOffboardingTrackerEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases/{caseId:long}/tracker",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetOffboardingTrackerQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("getOffboardingTracker")
            .WithTags("Tracking")
            .Produces<TrackerResponse>()
            .RequireAuthorization();
}

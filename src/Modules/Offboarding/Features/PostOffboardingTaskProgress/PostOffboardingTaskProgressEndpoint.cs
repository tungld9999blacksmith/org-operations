namespace HRM.Offboarding.Features.PostOffboardingTaskProgress;

internal sealed class PostOffboardingTaskProgressEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/tracker/progress",
                async (long caseId, TaskProgressBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PostOffboardingTaskProgressCommand(caseId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("postOffboardingTaskProgress")
            .WithTags("Tracking")
            .Produces<TrackerTaskResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

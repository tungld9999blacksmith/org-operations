namespace HRM.Offboarding.Features.CreateOffboardingPrepTask;

internal sealed class CreateOffboardingPrepTaskEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/prep-tasks",
                async (long caseId, PrepTaskWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingPrepTaskCommand(caseId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboardingPrepTask")
            .WithTags("Outcomes")
            .Produces<OffboardingPrepTaskResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

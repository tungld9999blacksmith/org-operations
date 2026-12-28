namespace HRM.Offboarding.Features.CreateOffboardingOutcome;

internal sealed class CreateOffboardingOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/steps/{stepId:long}/outcomes",
                async (long caseId, long stepId, OutcomeWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingOutcomeCommand(caseId, stepId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboardingOutcome")
            .WithTags("Outcomes")
            .Produces<OffboardingOutcomeResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

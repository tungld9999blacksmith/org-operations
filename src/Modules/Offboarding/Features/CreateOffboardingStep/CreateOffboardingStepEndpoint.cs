namespace HRM.Offboarding.Features.CreateOffboardingStep;

internal sealed class CreateOffboardingStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/steps",
                async (long caseId, StepWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingStepCommand(caseId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboardingStep")
            .WithTags("Steps")
            .Produces<OffboardingStepResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

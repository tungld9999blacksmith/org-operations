namespace HRM.Offboarding.Features.UpdateOffboardingStep;

internal sealed class UpdateOffboardingStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/offboarding/cases/{caseId:long}/steps/{stepId:long}",
                async (long caseId, long stepId, StepWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateOffboardingStepCommand(caseId, stepId, body), cancellationToken)).ToHttpResult())
            .WithName("updateOffboardingStep")
            .WithTags("Steps")
            .Produces<OffboardingStepResponse>()
            .RequireAuthorization();
}

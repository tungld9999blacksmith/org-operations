namespace HRM.Offboarding.Features.AssignOffboardingStep;

internal sealed class AssignOffboardingStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/offboarding/cases/{caseId:long}/steps/{stepId:long}/owner",
                async (long caseId, long stepId, StepOwnerBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AssignOffboardingStepCommand(caseId, stepId, body), cancellationToken)).ToHttpResult())
            .WithName("assignOffboardingStep")
            .WithTags("Steps")
            .Produces<OffboardingStepResponse>()
            .RequireAuthorization();
}

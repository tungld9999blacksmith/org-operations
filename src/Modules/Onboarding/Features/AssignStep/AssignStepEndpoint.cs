namespace HRM.Onboarding.Features.AssignStep;

internal sealed class AssignStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/onboarding/processes/{processId:long}/steps/{stepId:long}/owner",
                async (long processId, long stepId, StepOwnerBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AssignStepCommand(processId, stepId, body), cancellationToken)).ToHttpResult())
            .WithName("assignStep")
            .WithTags("Assignments")
            .Produces<StepResponse>()
            .RequireAuthorization();
}

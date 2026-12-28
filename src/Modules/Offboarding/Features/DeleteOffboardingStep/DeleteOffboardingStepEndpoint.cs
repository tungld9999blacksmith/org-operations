namespace HRM.Offboarding.Features.DeleteOffboardingStep;

internal sealed class DeleteOffboardingStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/offboarding/cases/{caseId:long}/steps/{stepId:long}",
                async (long caseId, long stepId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new DeleteOffboardingStepCommand(caseId, stepId), cancellationToken)).ToHttpResult())
            .WithName("deleteOffboardingStep")
            .WithTags("Steps")
            .Produces(StatusCodes.Status204NoContent)
            .RequireAuthorization();
}

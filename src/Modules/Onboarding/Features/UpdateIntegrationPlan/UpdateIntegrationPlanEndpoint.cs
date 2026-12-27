namespace HRM.Onboarding.Features.UpdateIntegrationPlan;

internal sealed class UpdateIntegrationPlanEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/onboarding/cases/{caseId:long}/integration-plan",
                async (long caseId, IntegrationPlanBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateIntegrationPlanCommand(caseId, body), cancellationToken)).ToHttpResult())
            .WithName("updateIntegrationPlan")
            .WithTags("Integration plan")
            .Produces<IntegrationPlanBody>()
            .RequireAuthorization();
}

namespace HRM.Onboarding.Features.GetIntegrationPlan;

internal sealed class GetIntegrationPlanEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/cases/{caseId:long}/integration-plan",
                async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetIntegrationPlanQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("getIntegrationPlan")
            .WithTags("Integration plan")
            .Produces<IntegrationPlanBody>()
            .RequireAuthorization();
}

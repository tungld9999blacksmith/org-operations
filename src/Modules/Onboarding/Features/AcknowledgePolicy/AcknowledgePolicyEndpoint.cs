namespace HRM.Onboarding.Features.AcknowledgePolicy;

internal sealed class AcknowledgePolicyEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/portal/policies/{policyId:long}/acknowledge", async (long policyId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new AcknowledgePolicyCommand(policyId), cancellationToken))
                    .ToHttpResult(home => Results.Created((string?)null, home)))
            .WithName("acknowledgePolicy")
            .WithTags("Portal")
            .Produces<PortalHomeResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.RequestMailForwarding;

internal sealed class RequestMailForwardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/access/{revocationId:long}/forwarding",
                async (long revocationId, ForwardingBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RequestMailForwardingCommand(revocationId, body), cancellationToken)).ToHttpResult())
            .WithName("requestMailForwarding")
            .WithTags("Recovery")
            .Produces<AccessRevocationResponse>()
            .RequireAuthorization();
}

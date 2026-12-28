namespace HRM.Offboarding.Features.CompleteAccessRevocation;

internal sealed class CompleteAccessRevocationEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/access/{revocationId:long}/complete",
                async (long revocationId, NoteBody? body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CompleteAccessRevocationCommand(revocationId, body ?? new NoteBody(null)), cancellationToken)).ToHttpResult())
            .WithName("completeAccessRevocation")
            .WithTags("Recovery")
            .Produces<AccessRevocationResponse>()
            .RequireAuthorization();
}

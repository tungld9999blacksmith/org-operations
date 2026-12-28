namespace HRM.Offboarding.Features.SubmitClearance;

internal sealed class SubmitClearanceEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/clearances/{clearanceId:long}",
                async (long clearanceId, ClearanceSubmitBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new SubmitClearanceCommand(clearanceId, body), cancellationToken)).ToHttpResult())
            .WithName("submitClearance")
            .WithTags("Clearance & Settlement")
            .Produces<ClearanceResponse>()
            .RequireAuthorization();
}

namespace HRM.Offboarding.Features.RecordExitInterview;

internal sealed class RecordExitInterviewEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/exit-interview",
                async (long leaverId, ExitInterviewBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RecordExitInterviewCommand(leaverId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("recordExitInterview")
            .WithTags("Exit interview")
            .Produces<ExitInterviewStatusResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

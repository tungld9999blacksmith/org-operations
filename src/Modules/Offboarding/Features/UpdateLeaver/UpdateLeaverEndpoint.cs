namespace HRM.Offboarding.Features.UpdateLeaver;

internal sealed class UpdateLeaverEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPatch("/offboarding/cases/{caseId:long}/leavers/{leaverId:long}",
                async (long caseId, long leaverId, LeaverUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateLeaverCommand(caseId, leaverId, body), cancellationToken)).ToHttpResult())
            .WithName("updateLeaver")
            .WithTags("Cases")
            .Produces<LeaverResponse>()
            .RequireAuthorization();
}

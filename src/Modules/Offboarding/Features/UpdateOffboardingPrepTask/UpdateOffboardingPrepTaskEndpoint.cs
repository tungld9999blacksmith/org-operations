namespace HRM.Offboarding.Features.UpdateOffboardingPrepTask;

internal sealed class UpdateOffboardingPrepTaskEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPatch("/offboarding/prep-tasks/{prepTaskId:long}",
                async (long prepTaskId, PrepTaskUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateOffboardingPrepTaskCommand(prepTaskId, body), cancellationToken)).ToHttpResult())
            .WithName("updateOffboardingPrepTask")
            .WithTags("Outcomes")
            .Produces<OffboardingPrepTaskResponse>()
            .RequireAuthorization();
}

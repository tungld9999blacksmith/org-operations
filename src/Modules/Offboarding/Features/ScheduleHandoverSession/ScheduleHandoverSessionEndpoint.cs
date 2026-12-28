namespace HRM.Offboarding.Features.ScheduleHandoverSession;

internal sealed class ScheduleHandoverSessionEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/handover/sessions",
                async (long leaverId, SessionWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ScheduleHandoverSessionCommand(leaverId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("scheduleHandoverSession")
            .WithTags("Handover")
            .Produces<HandoverSessionResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

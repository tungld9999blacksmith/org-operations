namespace HRM.Onboarding.Features.RecordAttendance;

internal sealed class RecordAttendanceEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/sessions/{sessionId:long}/attendance",
                async (long sessionId, AttendanceBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RecordAttendanceCommand(sessionId, body.Records), cancellationToken)).ToHttpResult())
            .WithName("recordAttendance")
            .WithTags("Sessions")
            .Produces<SessionResponse>()
            .RequireAuthorization();
}

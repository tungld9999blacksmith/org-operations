namespace HRM.Offboarding.Features.GetExitInterviewReport;

internal sealed class GetExitInterviewReportEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/exit-interviews/report",
                async (string? period, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetExitInterviewReportQuery(period), cancellationToken)).ToHttpResult())
            .WithName("getExitInterviewReport")
            .WithTags("Exit interview")
            .Produces<ExitReportResponse>()
            .RequireAuthorization();
}

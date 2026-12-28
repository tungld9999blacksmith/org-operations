namespace HRM.Offboarding.Features.ChangeLastWorkingDay;

internal sealed class ChangeLastWorkingDayEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/lwd",
                async (long caseId, LwdChangeBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ChangeLastWorkingDayCommand(caseId, body), cancellationToken)).ToHttpResult())
            .WithName("changeLastWorkingDay")
            .WithTags("Cases")
            .Produces<LwdChangeResponse>()
            .RequireAuthorization();
}

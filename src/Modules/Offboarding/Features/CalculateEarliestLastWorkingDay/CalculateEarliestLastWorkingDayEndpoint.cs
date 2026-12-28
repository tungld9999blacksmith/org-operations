namespace HRM.Offboarding.Features.CalculateEarliestLastWorkingDay;

internal sealed class CalculateEarliestLastWorkingDayEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/resignations/earliest-lwd",
                async (long employeeId, DateOnly? desiredDate, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CalculateEarliestLastWorkingDayQuery(employeeId, desiredDate), cancellationToken)).ToHttpResult())
            .WithName("calculateEarliestLastWorkingDay")
            .WithTags("Resignations")
            .Produces<EarliestLwdResponse>()
            .RequireAuthorization();
}

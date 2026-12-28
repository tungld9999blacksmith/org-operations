namespace HRM.Offboarding.Features.ReopenOffboardingOutcome;

internal sealed class ReopenOffboardingOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/outcomes/{outcomeId:long}/reopen",
                async (long outcomeId, ReasonBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ReopenOffboardingOutcomeCommand(outcomeId, body), cancellationToken)).ToHttpResult())
            .WithName("reopenOffboardingOutcome")
            .WithTags("Outcomes")
            .Produces<OffboardingOutcomeResponse>()
            .RequireAuthorization();
}

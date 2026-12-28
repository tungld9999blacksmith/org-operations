namespace HRM.Offboarding.Features.CompleteOffboardingOutcome;

internal sealed class CompleteOffboardingOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/outcomes/{outcomeId:long}/complete",
                async (long outcomeId, OutcomeCompleteBody? body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CompleteOffboardingOutcomeCommand(outcomeId, body ?? new OutcomeCompleteBody(null, null)), cancellationToken)).ToHttpResult())
            .WithName("completeOffboardingOutcome")
            .WithTags("Outcomes")
            .Produces<OffboardingOutcomeResponse>()
            .RequireAuthorization();
}

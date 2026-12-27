using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CompleteOutcome;

internal sealed class CompleteOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/outcomes/{outcomeId:long}/complete",
                async (long outcomeId, CompleteOutcomeBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CompleteOutcomeCommand(outcomeId, body.Result), cancellationToken)).ToHttpResult())
            .WithName("completeOutcome")
            .WithTags("Outcomes")
            .Produces<OutcomeResponse>()
            .RequireAuthorization();
}

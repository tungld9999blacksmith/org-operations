using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.AcknowledgeOutcome;

internal sealed class AcknowledgeOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/outcomes/{outcomeId:long}/acknowledge",
                async (long outcomeId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AcknowledgeOutcomeCommand(outcomeId), cancellationToken)).ToHttpResult())
            .WithName("acknowledgeOutcome")
            .WithTags("Outcomes")
            .Produces<OutcomeResponse>()
            .RequireAuthorization();
}

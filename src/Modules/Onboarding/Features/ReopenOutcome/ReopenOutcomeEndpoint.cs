using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.ReopenOutcome;

internal sealed class ReopenOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/outcomes/{outcomeId:long}/reopen",
                async (long outcomeId, ReasonBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ReopenOutcomeCommand(outcomeId, body.Reason), cancellationToken)).ToHttpResult())
            .WithName("reopenOutcome")
            .WithTags("Outcomes")
            .Produces<OutcomeResponse>()
            .RequireAuthorization();
}

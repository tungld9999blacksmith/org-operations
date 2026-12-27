using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateOutcome;

internal sealed class CreateOutcomeEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/steps/{stepId:long}/outcomes",
                async (long processId, long stepId, OutcomeBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOutcomeCommand(processId, stepId, body), cancellationToken))
                        .ToHttpResult(outcome => Results.Created((string?)null, outcome)))
            .WithName("createOutcome")
            .WithTags("Outcomes")
            .Produces<OutcomeResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

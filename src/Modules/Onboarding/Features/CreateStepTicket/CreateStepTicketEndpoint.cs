using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateStepTicket;

internal sealed class CreateStepTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/steps/{stepId:long}/tickets",
                async (long processId, long stepId, StepTicketBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateStepTicketCommand(processId, stepId, body), cancellationToken))
                        .ToHttpResult(ticket => Results.Created((string?)null, ticket)))
            .WithName("createStepTicket")
            .WithTags("Assignments")
            .Produces<ExecutionTicketResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

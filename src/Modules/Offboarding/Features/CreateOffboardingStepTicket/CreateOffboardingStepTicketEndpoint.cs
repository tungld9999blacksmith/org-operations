namespace HRM.Offboarding.Features.CreateOffboardingStepTicket;

internal sealed class CreateOffboardingStepTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/steps/{stepId:long}/tickets",
                async (long caseId, long stepId, StepTicketBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingStepTicketCommand(caseId, stepId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboardingStepTicket")
            .WithTags("Steps")
            .Produces<OffboardingTicketResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}

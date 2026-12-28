namespace HRM.Offboarding.Features.PostOffboardingMessage;

internal sealed class PostOffboardingMessageEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/messages",
                async (long caseId, MessageWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new PostOffboardingMessageCommand(caseId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("postOffboardingMessage")
            .WithTags("Tracking")
            .Produces<CaseMessageResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
